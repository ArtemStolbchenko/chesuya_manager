using lunch.Models.Events;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Events
{
    public sealed class EventLogTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string path;

        public EventLogTests()
        {
            path = Path.Combine(root, "lunch", "events.jsonl");
        }

        public void Dispose() => Directory.Delete(root, recursive: true);

        [Fact]
        public void Event_has_everything_it_was_reported_with()
        {
            using var log = new EventLog(path);
            var reported = Collect(log);
            var before = DateTimeOffset.Now;

            log.Info("Installed.", pack: "Chesuya");
            log.Warning("Came from its second place.", pack: "Chesuya", file: "mods/a.jar");
            log.Problem("Stopped.");

            Assert.Equal(
                [
                    (EventLevel.Info, "Installed.", "Chesuya", null),
                    (EventLevel.Warning, "Came from its second place.", "Chesuya", "mods/a.jar"),
                    (EventLevel.Problem, "Stopped.", null, null),
                ],
                reported.Select(e => (e.Level, e.Message, e.Pack, e.File)));
            Assert.All(reported, e => Assert.InRange(e.Time, before, DateTimeOffset.Now));
        }

        [Fact]
        public async Task Events_are_still_there_after_a_restart()
        {
            ConcurrentQueue<LogEvent> reported;
            using (var log = new EventLog(path))
            {
                reported = Collect(log);
                log.Info("First, with \"quotes\", ümlauts and\na second line.");
                log.Problem("Second.", pack: "Chesuya", file: "mods/a.jar");
            }

            using var restarted = new EventLog(path);
            restarted.Info("Third.");

            Assert.Equal(reported, await restarted.ReadEarlierAsync());
        }

        [Fact]
        public async Task First_start_has_no_earlier_events()
        {
            using var log = new EventLog(path);
            var reported = Collect(log);

            Assert.Empty(await log.ReadEarlierAsync());
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Events_can_be_reported_from_many_threads()
        {
            using (var log = new EventLog(path))
                Parallel.For(0, 500, i => log.Info($"Event {i}"));

            using var restarted = new EventLog(path);
            var messages = (await restarted.ReadEarlierAsync()).Select(e => e.Message);

            Assert.Equal(Enumerable.Range(0, 500).Select(i => $"Event {i}").Order(), messages.Order());
        }

        [Fact]
        public async Task Log_that_cannot_be_written_is_mentioned_once_and_saved_when_it_works_again()
        {
            // A folder in place of the file makes both reading and writing fail.
            Directory.CreateDirectory(path);

            using (var log = new EventLog(path))
            {
                var reported = Collect(log);
                log.Info("First.");
                await log.ReadEarlierAsync();
                log.Info("Second.");
                await log.ReadEarlierAsync();

                var warning = Assert.Single(reported, e => e.Level != EventLevel.Info);
                Assert.Equal(EventLevel.Warning, warning.Level);
                Assert.Equal(path, warning.File);

                Directory.Delete(path);
                log.Info("Third.");
            }

            using var restarted = new EventLog(path);
            var saved = await restarted.ReadEarlierAsync();

            Assert.Equal(4, saved.Count);
            Assert.Equal(["First.", "Second.", "Third."], saved.Where(e => e.Level == EventLevel.Info).Select(e => e.Message));
        }

        [Theory]
        [InlineData("{\"Time\":\"2026-12-2")]
        [InlineData("null")]
        [InlineData("{}")]
        [InlineData("{\"Time\":\"2026-12-26T12:00:00+00:00\",\"Level\":\"Unheard\",\"Message\":\"x\"}")]
        [InlineData("{\"Time\":\"2026-12-26T12:00:00+00:00\",\"Level\":\"Info\",\"Message\":null}")]
        public async Task Damaged_entry_does_not_take_others_with_it(string damaged)
        {
            using (var log = new EventLog(path))
                log.Info("Before.");

            // No line break at the end, as if lunch was cut off while writing.
            File.AppendAllText(path, damaged);

            using (var log = new EventLog(path))
                log.Info("After.");

            using var restarted = new EventLog(path);
            var events = await restarted.ReadEarlierAsync();

            Assert.Equal(3, events.Count);
            Assert.Equal("Before.", events[0].Message);
            Assert.Equal(EventLevel.Warning, events[1].Level);
            Assert.Contains("damaged", events[1].Message);
            Assert.Equal("After.", events[2].Message);
        }

        private static ConcurrentQueue<LogEvent> Collect(EventLog log)
        {
            var events = new ConcurrentQueue<LogEvent>();
            log.Reported += events.Enqueue;
            return events;
        }
    }
}
