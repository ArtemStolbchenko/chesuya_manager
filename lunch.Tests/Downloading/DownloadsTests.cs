using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Internet;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Downloading
{
    public sealed class DownloadsTests : IDisposable
    {
        private const string Abc = "a9993e364706816aba3e25717850c26c9cd0d89d";

        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string target;
        private readonly EventLog log;
        private readonly ConcurrentQueue<LogEvent> reported = [];
        private readonly FakePlaces places = new();

        public DownloadsTests()
        {
            target = Path.Combine(root, "mods", "a.jar");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            log.Reported += reported.Enqueue;
            places.Files["good"] = "abc";
            places.Files["wrong"] = "a longer file that is not the right one";
            places.Answers["cut"] = () => new CutOff();
            places.Answers["offline"] = () => throw new NoInternetException();
        }

        public void Dispose()
        {
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task First_place_that_works_is_used_without_a_warning()
        {
            places.Files["later"] = "abc";

            await FetchAsync(FakePlaces.At("good"), FakePlaces.At("later"), new UnknownPlace("new-kind"));

            Assert.Equal("abc", File.ReadAllText(target));
            Assert.Equal(["good"], places.Asked);
            Assert.Empty(reported);
        }

        [Theory]
        [InlineData("down", "Server down.")]
        [InlineData("wrong", "different file")]
        [InlineData("cut", "cut off")]
        public async Task Next_place_is_used_with_a_warning(string failing, string reason)
        {
            await FetchAsync(FakePlaces.At(failing), FakePlaces.At("good"));

            Assert.Equal("abc", File.ReadAllText(target));
            Assert.Equal([failing, "good"], places.Asked.Distinct());
            var warning = Assert.Single(reported);
            Assert.Equal(
                (EventLevel.Warning, "chesuya", "mods/a.jar"), (warning.Level, warning.Pack, warning.File));
            Assert.Contains("mods/a.jar was downloaded from https://test/good", warning.Message);
            Assert.Contains($"https://test/{failing}: ", warning.Message);
            Assert.Contains(reason, warning.Message);
        }

        [Fact]
        public async Task Every_place_is_listed_in_order_if_none_works()
        {
            var failure = await Assert.ThrowsAsync<DownloadFailedException>(() => FetchAsync(
                new UnknownPlace("new-kind"), FakePlaces.At("down"), FakePlaces.At("cut"), FakePlaces.At("wrong")));

            var lines = failure.Message.Split('\n');
            Assert.Contains("mods/a.jar can't be downloaded from any", lines[0]);
            Assert.Equal(5, lines.Length);
            Assert.StartsWith("- \"new-kind\": Skipped", lines[1]);
            Assert.Equal("- https://test/down: Server down.", lines[2]);
            Assert.StartsWith("- https://test/cut: The download was cut off.", lines[3]);
            Assert.StartsWith("- https://test/wrong: It gave a different file", lines[4]);
            Assert.False(File.Exists(target));
            Assert.Empty(reported);
        }

        [Fact]
        public async Task Without_internet_the_other_online_places_are_not_tried()
        {
            var failure = await Assert.ThrowsAsync<DownloadFailedException>(
                () => FetchAsync(FakePlaces.At("offline"), FakePlaces.At("good")));

            Assert.Contains("because there is no internet", failure.Message.Split('\n')[0]);
            Assert.Contains("- https://test/good: Not tried", failure.Message);
            Assert.Equal(["offline"], places.Asked.Distinct());
        }

        [Fact]
        public async Task Existing_file_is_never_touched()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.WriteAllText(target, "the player's");

            await Assert.ThrowsAsync<IOException>(() => FetchAsync(FakePlaces.At("good")));

            Assert.Equal("the player's", File.ReadAllText(target));
        }

        private Task FetchAsync(params Place[] from) =>
            new Downloads([places], log, Path.Combine(root, "kept"), FakePlaces.Quick).FetchAsync(
                new LockedFile(Abc, from), target, "mods/a.jar", "chesuya");

        /// <summary>Gives the start of the right file, and then loses the connection.</summary>
        private sealed class CutOff() : MemoryStream("ab"u8.ToArray())
        {
            public override async ValueTask<int> ReadAsync(
                Memory<byte> buffer, System.Threading.CancellationToken cancellationToken = default) =>
                await base.ReadAsync(buffer, cancellationToken) is > 0 and var count
                    ? count
                    : throw new IOException("Connection lost.");
        }
    }
}
