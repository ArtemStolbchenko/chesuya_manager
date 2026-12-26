using lunch.Models.Events;
using lunch.ViewModels;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.ViewModels
{
    public sealed class EventLogViewModelTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string path;
        private readonly EventLog log;
        private readonly EventLogViewModel window;

        public EventLogViewModelTests()
        {
            path = Path.Combine(root, "events.jsonl");

            using (var earlier = new EventLog(path))
            {
                earlier.Info("Earlier 1.");
                earlier.Problem("Earlier 2.");
            }

            log = new EventLog(path);
            window = new EventLogViewModel(log, action => action());
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public void Info_shows_no_notice()
        {
            log.Info("Fine.");

            Assert.False(window.HasNotice);
        }

        [Fact]
        public async Task Warning_shows_a_notice_that_leads_to_its_details()
        {
            log.Warning("Careful.", pack: "Chesuya");
            log.Info("Fine.");

            Assert.True(window.HasNotice);
            Assert.False(window.IsOpen);
            Assert.Equal("Careful.", window.Notice!.Message);

            await window.ShowNoticeCommand.ExecuteAsync(null);

            Assert.True(window.IsOpen);
            Assert.Equal("Careful.", window.SelectedEvent!.Message);
            Assert.False(window.HasNotice);
        }

        [Fact]
        public void Later_warning_does_not_hide_a_problem()
        {
            log.Warning("First.");
            log.Problem("Broken.");
            log.Warning("Last.");

            Assert.Equal("Broken.", window.Notice!.Message);
            Assert.Equal("and 2 more", window.MoreNoticesText);

            window.DismissNoticeCommand.Execute(null);

            Assert.False(window.HasNotice);
            Assert.Null(window.MoreNoticesText);
        }

        [Fact]
        public async Task Open_list_shows_all_events_once_and_newest_first()
        {
            log.Info("Now 1.");
            await window.OpenCommand.ExecuteAsync(null);
            window.CloseCommand.Execute(null);
            await window.OpenCommand.ExecuteAsync(null);
            log.Info("Now 2.");

            Assert.Equal(
                ["Now 2.", "Now 1.", "Earlier 2.", "Earlier 1."],
                window.Events.Select(e => e.Message));
        }

        [Fact]
        public async Task Copy_gives_all_events_as_text_oldest_first()
        {
            log.Warning("Careful.", pack: "Chesuya", file: "mods/a.jar");
            var copied = "";

            await window.CopyAsync(text =>
            {
                copied = text;
                return Task.CompletedTask;
            });

            var lines = copied.Split(Environment.NewLine);
            Assert.Equal(3, lines.Length);
            Assert.EndsWith("  Info  Earlier 1.", lines[0]);
            Assert.EndsWith("  Problem  Earlier 2.", lines[1]);
            Assert.EndsWith("  Warning  Careful. (Pack: Chesuya, file: mods/a.jar)", lines[2]);
            Assert.StartsWith(window.Events[0].TimeText, lines[2]);
        }

        [Fact]
        public async Task Failed_copy_shows_a_notice()
        {
            await window.CopyAsync(_ => throw new InvalidOperationException("Clipboard is busy."));

            Assert.Contains("Clipboard is busy.", window.Notice!.Message);
        }
    }
}
