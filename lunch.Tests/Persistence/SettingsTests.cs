using lunch.Models.Events;
using lunch.Persistence;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Persistence
{
    public sealed class SettingsTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string folder;
        private readonly string path;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];

        public SettingsTests()
        {
            folder = Path.Combine(root, "lunch");
            path = Path.Combine(folder, "settings.json");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task First_start_has_defaults_and_nothing_to_report()
        {
            Assert.Null(await ReadUsernameAsync());
            Assert.Empty(reported);
        }

        [Theory]
        [InlineData("aLeX_01")]
        [InlineData("abc")]
        [InlineData("ABCDEFGHIJKLMNOP")]
        public async Task Username_survives_a_restart_exactly_as_typed(string username)
        {
            await SaveUsernameAsync(username);

            Assert.Equal(username, await ReadUsernameAsync());
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Changing_only_upper_and_lower_case_is_saved()
        {
            await SaveUsernameAsync("alex");
            await SaveUsernameAsync("Alex");

            Assert.Equal("Alex", await ReadUsernameAsync());
        }

        [Theory]
        [InlineData("", "at least 3")]
        [InlineData("ab", "at least 3")]
        [InlineData("ABCDEFGHIJKLMNOPQ", "at most 16")]
        [InlineData("my name", "letters A to Z")]
        [InlineData("Alex ", "letters A to Z")]
        [InlineData("a-b-c", "letters A to Z")]
        [InlineData("Jürgen", "letters A to Z")]
        [InlineData("Артем", "letters A to Z")]
        public async Task Username_Minecraft_would_not_accept_is_refused_with_a_reason(string username, string reason)
        {
            await SaveUsernameAsync("Alex");

            var refusal = await Assert.ThrowsAsync<ArgumentException>(() => SaveUsernameAsync(username));

            Assert.Contains(reason, refusal.Message);
            Assert.Equal("Alex", await ReadUsernameAsync());
        }

        [Fact]
        public async Task Closing_lunch_right_after_a_change_still_saves_it()
        {
            using (var settings = new Settings(path, log))
                _ = settings.ChangeAsync(s => s with { Username = "Alex" });

            Assert.Equal("Alex", await ReadUsernameAsync());
        }

        [Fact]
        public async Task Crash_while_saving_leaves_the_old_settings()
        {
            await SaveUsernameAsync("Alex");
            File.WriteAllText(path + ".tmp", "{ \"Usern");

            Assert.Equal("Alex", await ReadUsernameAsync());

            await SaveUsernameAsync("Steve");

            Assert.Equal("Steve", await ReadUsernameAsync());
            Assert.Equal([path], Directory.GetFiles(folder));
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Failed_save_leaves_the_old_file_and_is_mentioned_once()
        {
            await SaveUsernameAsync("Alex");
            var before = File.ReadAllText(path);

            // A folder in place of the temporary file makes saving fail.
            Directory.CreateDirectory(path + ".tmp");

            using var settings = new Settings(path, log);
            await settings.ChangeAsync(s => s with { Username = "Steve" });
            await settings.ChangeAsync(s => s with { Username = "Steven" });

            Assert.Equal(before, File.ReadAllText(path));
            Assert.Equal("Steven", (await settings.ReadAsync()).Username);
            var warning = Assert.Single(reported);
            Assert.Equal(EventLevel.Warning, warning.Level);
            Assert.Equal(path, warning.File);

            Directory.Delete(path + ".tmp");
            await settings.ChangeAsync(s => s);

            Assert.Equal("Steven", await ReadUsernameAsync());
        }

        [Theory]
        [InlineData("")]
        [InlineData("\0\0\0\0")]
        [InlineData("null")]
        [InlineData("{ \"Username\": \"Al")]
        [InlineData("{ \"Username\": 5 }")]
        [InlineData("{ \"Username\": \"not valid\" }")]
        public async Task Damaged_file_is_kept_and_reported_and_lunch_starts_with_defaults(string damaged)
        {
            Directory.CreateDirectory(folder);
            File.WriteAllText(path, damaged);

            Assert.Null(await ReadUsernameAsync());

            var kept = Assert.Single(Directory.GetFiles(folder));
            Assert.NotEqual(path, kept);
            Assert.Equal(damaged, File.ReadAllText(kept));
            var warning = Assert.Single(reported);
            Assert.Equal(EventLevel.Warning, warning.Level);
            Assert.Contains(Path.GetFileName(kept), warning.Message);

            await SaveUsernameAsync("Alex");

            Assert.Equal("Alex", await ReadUsernameAsync());
            Assert.Equal(damaged, File.ReadAllText(kept));
        }

        [Fact]
        public async Task Second_damaged_file_does_not_replace_the_first()
        {
            Directory.CreateDirectory(folder);
            foreach (var damaged in new[] { "first", "second" })
            {
                File.WriteAllText(path, damaged);
                await ReadUsernameAsync();
            }

            Assert.Equal(["first", "second"], Directory.GetFiles(folder).Select(File.ReadAllText).Order());
        }

        [Fact]
        public async Task File_that_cannot_be_opened_is_reported_and_never_overwritten()
        {
            await SaveUsernameAsync("Alex");
            var before = File.ReadAllText(path);
            using var settings = new Settings(path, log);

            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
                Assert.Null((await settings.ReadAsync()).Username);

            Assert.Equal(EventLevel.Warning, Assert.Single(reported).Level);
            Assert.Equal([path], Directory.GetFiles(folder));

            await settings.ChangeAsync(s => s with { Username = "Steve" });

            Assert.Equal("Steve", await ReadUsernameAsync());
            Assert.Equal(before, File.ReadAllText(Assert.Single(Directory.GetFiles(folder), f => f != path)));
        }

        private async Task SaveUsernameAsync(string username)
        {
            using var settings = new Settings(path, log);
            await settings.ChangeAsync(s => s with { Username = username });
        }

        private async Task<string?> ReadUsernameAsync()
        {
            using var settings = new Settings(path, log);
            return (await settings.ReadAsync()).Username;
        }
    }
}
