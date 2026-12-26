using lunch.Models.Events;
using lunch.Models.Sources;
using lunch.Persistence;
using lunch.ViewModels;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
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
        private Settings settings;
        private BlueprintListViewModel window;

        public BlueprintListViewModelTests()
        {
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            (settings, window) = Start();
        }

        public void Dispose()
        {
            settings.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task First_start_asks_for_a_folder()
        {
            await window.ListAsync();

            Assert.Null(window.Folder);
            Assert.Contains("Choose the folder", window.Message);
            Assert.Empty(reported);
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

        private (Settings, BlueprintListViewModel) Start()
        {
            var started = new Settings(Path.Combine(root, "settings.json"), log);
            return (started, new BlueprintListViewModel(source, started, log));
        }

        private static IReadOnlyList<ListedBlueprint> List(params ListedBlueprint[] blueprints) => blueprints;

        private sealed class FakeSource : IBlueprintSource
        {
            public Func<Task<IReadOnlyList<ListedBlueprint>>> Answer { get; set; } = () => Task.FromResult(List());

            public bool NeedsInternet => false;

            public Task<IReadOnlyList<ListedBlueprint>> ListAsync() => Answer();
        }
    }
}
