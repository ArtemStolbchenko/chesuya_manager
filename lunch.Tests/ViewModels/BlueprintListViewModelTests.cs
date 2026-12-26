using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using lunch.Tests.Downloading;
using lunch.Tests.Games;
using lunch.ViewModels;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.ViewModels
{
    public sealed class BlueprintListViewModelTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakeSource source = new();
        private readonly FakeSource repo = new();
        private readonly FakePlaces places = new();
        private readonly FakeMinecraft minecraft;
        private readonly LockedVersion version;
        private readonly TaskCompletionSource<StartCommand> started = new();
        private readonly TaskCompletionSource<int> gameClosed = new();
        private Settings settings;
        private BlueprintListViewModel window;

        public BlueprintListViewModelTests()
        {
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            minecraft = new FakeMinecraft(places);
            version = minecraft.Publish();
            (settings, window) = Start();
        }

        public void Dispose()
        {
            settings.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task First_start_shows_the_repo()
        {
            repo.Answer = () => Task.FromResult(List(Usable("a")));

            await window.ListAsync();

            Assert.Null(window.Folder);
            Assert.Equal(GitSource.UsualAddress, window.Place);
            Assert.Equal("a", Assert.Single(window.Blueprints).Id);
            Assert.Null(window.Message);
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Empty_repo_says_so()
        {
            await window.ListAsync();

            Assert.Contains($"no blueprints in {GitSource.UsualAddress} yet", window.Message);
            Assert.Equal(EventLevel.Warning, Assert.Single(reported).Level);
        }

        [Fact]
        public async Task Known_blueprints_are_shown_while_the_repo_is_checked()
        {
            var slow = new TaskCompletionSource<IReadOnlyList<ListedBlueprint>>();
            var asked = new TaskCompletionSource();
            repo.Known = new SourceListing(List(Usable("old")));
            repo.Note = "Three days old.";
            repo.Answer = () =>
            {
                asked.SetResult();
                return slow.Task;
            };

            var listing = window.ListAsync();
            await asked.Task;

            Assert.True(Assert.Single(window.Blueprints, row => row.Id == "old").CanInstall);
            Assert.Contains("Looking for changes", window.Note);
            Assert.Null(window.Message);

            slow.SetResult(List(Usable("new")));
            await listing;

            Assert.Equal("new", Assert.Single(window.Blueprints).Id);
            Assert.Equal("Three days old.", window.Note);
        }

        [Fact]
        public async Task Player_can_go_back_from_a_folder_to_the_repo()
        {
            repo.Answer = () => Task.FromResult(List(Usable("from-repo")));
            source.Answer = () => Task.FromResult(List(Usable("from-folder")));

            await window.ChooseAsync("/packs");
            Assert.Equal("from-folder", Assert.Single(window.Blueprints).Id);
            Assert.Equal("/packs", window.Place);

            await window.UseRepoCommand.ExecuteAsync(null);
            Assert.Equal("from-repo", Assert.Single(window.Blueprints).Id);
            Assert.Null((await settings.ReadAsync()).BlueprintFolder);
        }

        [Fact]
        public async Task Chosen_folder_is_listed_again_after_a_restart()
        {
            source.Answer = () => Task.FromResult(List(new BrokenBlueprint("/packs/blueprints/a", "Bad.")));
            await window.ChooseAsync("/packs");

            settings.Dispose();
            (settings, window) = Start();
            await window.ListAsync();

            Assert.Equal("/packs", window.Folder);
            Assert.Equal("a", Assert.Single(window.Blueprints).Id);
            Assert.Null(window.Message);
        }

        [Fact]
        public async Task Broken_blueprint_is_reported()
        {
            source.Answer = () => Task.FromResult(List(new BrokenBlueprint("/packs/blueprints/a", "Bad.")));

            await window.ChooseAsync("/packs");

            var warning = Assert.Single(reported);
            Assert.Equal((EventLevel.Warning, "Bad.", "a"), (warning.Level, warning.Message, warning.Pack));
        }

        [Fact]
        public async Task Folder_without_blueprints_says_so()
        {
            await window.ChooseAsync("/packs");

            Assert.Contains("no blueprints in \"/packs\"", window.Message);
            Assert.Equal(EventLevel.Warning, Assert.Single(reported).Level);
        }

        [Fact]
        public async Task Missing_folder_says_so_until_it_is_back()
        {
            source.Answer = () => throw new SourceUnavailableException("Gone.");
            await window.ChooseAsync("/packs");

            Assert.Equal("Gone.", window.Message);
            Assert.Equal(EventLevel.Problem, Assert.Single(reported).Level);

            source.Answer = () => Task.FromResult(List(new BrokenBlueprint("/packs/blueprints/a", "Bad.")));
            await window.LookAgainCommand.ExecuteAsync(null);

            Assert.Null(window.Message);
            Assert.Single(window.Blueprints);
        }

        [Fact]
        public async Task Slow_folder_does_not_replace_the_one_chosen_after_it()
        {
            var slow = new TaskCompletionSource<IReadOnlyList<ListedBlueprint>>();
            var asked = new TaskCompletionSource();
            source.Answer = () =>
            {
                asked.SetResult();
                return slow.Task;
            };

            var choosingSlow = window.ChooseAsync("/slow");
            await asked.Task;
            Assert.Contains("Looking", window.Message);

            source.Answer = () => Task.FromResult(List(new BrokenBlueprint("/fast/blueprints/fast", "Bad.")));
            await window.ChooseAsync("/fast");
            slow.SetResult(List(new BrokenBlueprint("/slow/blueprints/slow", "Bad.")));
            await choosingSlow;

            Assert.Equal("/fast", window.Folder);
            Assert.Equal("fast", Assert.Single(window.Blueprints).Id);
            Assert.Equal("fast", Assert.Single(reported).Pack);
        }

        [Fact]
        public async Task Installed_pack_is_shown_after_a_restart_even_if_the_source_is_gone()
        {
            source.Answer = () => Task.FromResult(List(Usable("a"), Usable("b")));
            await window.ChooseAsync("/packs");
            Assert.All(window.Blueprints, row => Assert.True(row.CanInstall));

            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);

            Assert.Equal([true, false], window.Blueprints.Select(row => row.IsInstalled));
            Assert.Equal([false, true], window.Blueprints.Select(row => row.CanInstall));

            source.Answer = () => throw new SourceUnavailableException("Gone.");
            settings.Dispose();
            (settings, window) = Start();
            await window.ListAsync();

            var row = Assert.Single(window.Blueprints);
            Assert.Equal(("a", "Pack a", true, false), (row.Id, row.Name, row.IsInstalled, row.CanInstall));
            Assert.Equal("Gone.", window.Message);
        }

        [Fact]
        public async Task Pack_installed_while_the_list_is_read_again_is_shown_as_installed()
        {
            source.Answer = () => Task.FromResult(List(Usable("a")));
            await window.ChooseAsync("/packs");
            var row = window.Blueprints[0];

            var slow = new TaskCompletionSource<IReadOnlyList<ListedBlueprint>>();
            var asked = new TaskCompletionSource();
            source.Answer = () =>
            {
                asked.SetResult();
                return slow.Task;
            };
            var listing = window.ListAsync();
            await asked.Task;
            await window.InstallCommand.ExecuteAsync(row);
            slow.SetResult(List(Usable("a")));
            await listing;

            Assert.True(Assert.Single(window.Blueprints).IsInstalled);
        }

        [Fact]
        public async Task Failed_install_can_be_tried_again()
        {
            source.Answer = () => Task.FromResult(List(Usable("a")));
            await window.ChooseAsync("/packs");
            var inTheWay = Directory.CreateDirectory(Path.Combine(root, "packs", "a"));

            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);

            Assert.True(window.Blueprints[0].CanInstall);
            Assert.Equal(EventLevel.Problem, Assert.Single(reported).Level);

            inTheWay.Delete();
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);

            Assert.True(window.Blueprints[0].IsInstalled);
        }

        [Fact]
        public async Task Changed_blueprint_offers_an_update_and_never_forces_it()
        {
            repo.Answer = () => Task.FromResult(List(Usable("a"), Usable("b")));
            await window.ListAsync();
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);
            Assert.Equal((true, false), (window.Blueprints[0].CanPlay, window.Blueprints[0].CanUpdate));

            var file = Path.Combine(root, "source", "a", "files", "mods", "new.jar");
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, "abc");
            await window.ListAsync();

            Assert.Equal([true, false], window.Blueprints.Select(row => row.CanUpdate));
            Assert.True(window.Blueprints[0].CanPlay);
            var installed = Path.Combine(root, "packs", "a", "game", "mods", "new.jar");
            Assert.False(File.Exists(installed));

            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);

            Assert.True(File.Exists(installed));
            Assert.Equal((true, false), (window.Blueprints[0].CanPlay, window.Blueprints[0].CanUpdate));
        }

        [Fact]
        public async Task Play_is_off_without_a_valid_username_and_during_the_game()
        {
            source.Answer = () => Task.FromResult(List(Usable("a"), Usable("b")));
            await window.ChooseAsync("/packs");
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);
            var row = window.Blueprints[0];
            Assert.Equal([true, false], window.Blueprints.Select(r => r.CanPlay));
            Assert.False(window.PlayCommand.CanExecute(row));

            window.Username = "Notch";
            Assert.True(window.PlayCommand.CanExecute(row));
            window.Username = null;
            Assert.False(window.PlayCommand.CanExecute(row));

            window.Username = "Notch";
            var playing = window.PlayCommand.ExecuteAsync(row);
            Assert.Contains("Notch", (await started.Task).Arguments);
            Assert.False(window.PlayCommand.CanExecute(row));

            // Rows that are made again show it too.
            await window.ListAsync();
            row = window.Blueprints[0];
            Assert.Equal((true, false, false), (row.IsPlaying, row.CanPlay, row.CanUpdate));
            Assert.False(window.Blueprints[1].IsPlaying);

            gameClosed.SetResult(0);
            await playing;

            Assert.Equal((false, true), (row.IsPlaying, row.CanPlay));
            Assert.True(window.PlayCommand.CanExecute(row));
        }

        [Fact]
        public async Task Pack_without_Minecraft_is_not_called_installed()
        {
            source.Answer = () => Task.FromResult(List(Usable("a")));
            await window.ChooseAsync("/packs");
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);
            var record = Path.Combine(root, "packs", "a", "pack.json");
            File.WriteAllText(
                record, File.ReadAllText(record).Replace("\"hasMinecraft\": true", "\"hasMinecraft\": false"));

            await window.ListAsync();

            var row = Assert.Single(window.Blueprints);
            Assert.Equal((false, false), (row.IsInstalled, row.CanInstall));
            Assert.Contains("without Minecraft", row.Problem);
        }

        [Fact]
        public async Task Progress_is_shown_until_the_install_is_done()
        {
            var usable = Usable("a");
            var file = new LockedFile("a9993e364706816aba3e25717850c26c9cd0d89d", [FakePlaces.At("slow")]);
            usable = usable with { Blueprint = usable.Blueprint with { Downloads = [new("mods/a.jar", file)] } };
            source.Answer = () => Task.FromResult(List(usable));
            await window.ChooseAsync("/packs");
            places.Files["slow"] = "abc";
            var goOn = new TaskCompletionSource();
            places.Before = () => goOn.Task;

            var installing = window.InstallCommand.ExecuteAsync(window.Blueprints[0]);

            try
            {
                for (var i = 0; i < 500 && window.Blueprints[0].Progress is null; i++)
                    await Task.Delay(10);

                Assert.Equal(new InstallProgress(0, 1), window.Blueprints[0].Progress);
                Assert.Contains("0 of 1", window.Blueprints[0].InstallingText);

                // Rows that are made again show it too.
                await window.ListAsync();
                Assert.Equal(new InstallProgress(0, 1), window.Blueprints[0].Progress);
            }
            finally
            {
                goOn.SetResult();
            }

            await installing;
            Assert.Null(window.Blueprints[0].Progress);
            Assert.True(window.Blueprints[0].IsInstalled);
        }

        [Fact]
        public async Task Damaged_pack_offers_repair_until_it_is_whole()
        {
            source.Answer = () => Task.FromResult(List(Usable("a"), Usable("b")));
            await window.ChooseAsync("/packs");
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);
            window.Username = "Notch";
            var jar = Path.Combine(root, "packs", "a", "versions", "1.20.1", "1.20.1.jar");
            File.Delete(jar);
            Assert.False(window.Blueprints[0].CanRepair);

            await window.PlayCommand.ExecuteAsync(window.Blueprints[0]);

            // Rows that are made again show it too.
            await window.ListAsync();
            var row = window.Blueprints[0];
            Assert.Equal((true, false), (row.CanRepair, row.CanPlay));
            Assert.Contains("missing or damaged", row.DamageNote);
            Assert.False(window.Blueprints[1].CanRepair);

            var online = places.Files["client.jar"];
            places.Files.Remove("client.jar");
            await window.RepairCommand.ExecuteAsync(row);
            Assert.True(row.CanRepair);

            places.Files["client.jar"] = online;
            var goOn = new TaskCompletionSource();
            places.Before = () => goOn.Task;
            var repairing = window.RepairCommand.ExecuteAsync(row);
            Assert.Contains("Repairing", row.InstallingText);
            Assert.False(window.InstallCommand.CanExecute(window.Blueprints[1]));
            goOn.SetResult();
            await repairing;

            Assert.True(File.Exists(jar));
            Assert.Equal((false, true, "Play"), (row.CanRepair, row.CanPlay, row.PlayText));
            Assert.Null(row.DamageNote);
            Assert.True(window.InstallCommand.CanExecute(window.Blueprints[1]));
        }

        [Fact]
        public async Task Pack_without_one_of_its_mods_can_be_played_anyway()
        {
            var mod = Path.Combine(root, "source", "a", "files", "mods", "a.jar");
            Directory.CreateDirectory(Path.GetDirectoryName(mod)!);
            File.WriteAllText(mod, "abc");
            source.Answer = () => Task.FromResult(List(Usable("a")));
            await window.ChooseAsync("/packs");
            var row = window.Blueprints[0];
            await window.InstallCommand.ExecuteAsync(row);
            window.Username = "Notch";
            File.Delete(Path.Combine(root, "packs", "a", "game", "mods", "a.jar"));

            await window.PlayCommand.ExecuteAsync(row);
            Assert.Equal((true, true, "Play anyway"), (row.CanRepair, row.CanPlay, row.PlayText));
            Assert.False(started.Task.IsCompleted);

            gameClosed.SetResult(0);
            await window.PlayCommand.ExecuteAsync(row);
            Assert.True(started.Task.IsCompleted);
        }

        [Fact]
        public async Task Update_to_another_minecraft_is_named_before_it_starts()
        {
            source.Answer = () => Task.FromResult(List(Usable("a")));
            await window.ChooseAsync("/packs");
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);
            Assert.Null(window.Blueprints[0].UpdateNote);

            var newer = Usable("a");
            newer = newer with
            {
                Blueprint = newer.Blueprint with { Minecraft = newer.Blueprint.Minecraft with { Version = "1.20.2" } },
            };
            source.Answer = () => Task.FromResult(List(newer));
            await window.ListAsync();

            Assert.True(window.Blueprints[0].CanUpdate);
            Assert.Contains(
                "from Minecraft 1.20.1 without a loader to Minecraft 1.20.2 without a loader",
                window.Blueprints[0].UpdateNote);
        }

        [Fact]
        public async Task Unplugging_a_drive_during_an_install_does_not_offer_an_update()
        {
            source.Answer = () => Task.FromResult(List(Usable("a")));
            var bundled = Path.Combine(root, "source", "a", "files", "mods");
            Directory.CreateDirectory(bundled);
            File.WriteAllText(Path.Combine(bundled, "a.jar"), "abc");
            await window.ChooseAsync("/packs");
            places.Before = () =>
            {
                if (Directory.Exists(Path.Combine(root, "source")))
                    Directory.Move(Path.Combine(root, "source"), Path.Combine(root, "unplugged"));

                return Task.CompletedTask;
            };

            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);

            Assert.True(window.Blueprints[0].IsInstalled);
            Assert.False(window.Blueprints[0].CanUpdate);
            Assert.True(File.Exists(Path.Combine(root, "packs", "a", "game", "mods", "a.jar")));
        }

        [Fact]
        public async Task Pack_that_is_gone_can_be_installed_again_but_not_repaired()
        {
            source.Answer = () => Task.FromResult(List(Usable("a")));
            await window.ChooseAsync("/packs");
            await window.InstallCommand.ExecuteAsync(window.Blueprints[0]);
            window.Username = "Notch";
            File.Delete(Path.Combine(root, "packs", "a", "versions", "1.20.1", "1.20.1.jar"));
            await window.PlayCommand.ExecuteAsync(window.Blueprints[0]);
            var row = window.Blueprints[0];
            Assert.True(row.CanRepair);
            Directory.Delete(Path.Combine(root, "packs", "a"), recursive: true);

            await window.RepairCommand.ExecuteAsync(row);

            Assert.False(row.CanRepair);
            Assert.Null(row.DamageNote);
            Assert.True(row.CanInstall);
        }

        private UsableBlueprint Usable(string id) => new(
            FakeBlueprint.Folder(root, "source", id),
            new Blueprint(
                id, $"Pack {id}", "", version, null, [], null));

        private (Settings, BlueprintListViewModel) Start()
        {
            var saved = new Settings(Path.Combine(root, "settings.json"), log);
            var downloads = new Downloads([places], log, Path.Combine(root, "downloads"), FakePlaces.Quick);
            var packs = new InstalledPacks(root, log, downloads, minecraft.Files(root, downloads, log), run: Run);
            return (saved, new BlueprintListViewModel(source, repo, packs, saved, log));
        }

        private Task<int> Run(StartCommand command)
        {
            started.SetResult(command);
            return gameClosed.Task;
        }

        private static IReadOnlyList<ListedBlueprint> List(params ListedBlueprint[] blueprints) => blueprints;

        private sealed class FakeSource : IBlueprintSource
        {
            public Func<Task<IReadOnlyList<ListedBlueprint>>> Answer { get; set; } = () => Task.FromResult(List());

            public bool NeedsInternet => false;

            public SourceListing? Known { get; set; }

            public string? Note { get; set; }

            public Task<SourceListing?> ListKnownAsync() => Task.FromResult(Known);

            public async Task<SourceListing> ListAsync() => new(await Answer(), Note);
        }
    }
}
