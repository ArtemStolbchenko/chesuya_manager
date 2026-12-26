using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Internet;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Downloading
{
    /// <summary>
    /// Fetches over a real connection, from a server that misbehaves. Runs alone, because the server is in this
    /// process too: when other tests keep all threads busy, it can't answer within the short time limit.
    /// </summary>
    [CollectionDefinition(nameof(BadConnectionTests), DisableParallelization = true)]
    [Collection(nameof(BadConnectionTests))]
    public sealed class BadConnectionTests : IDisposable
    {
        private static readonly DownloadLimits Limits =
            new(TimeSpan.FromSeconds(1), [TimeSpan.Zero, TimeSpan.Zero], 3);

        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string kept;
        private readonly string target;
        private readonly EventLog log;
        private readonly Network network = new(isOnline: () => Task.FromResult(true));
        private readonly BadServer server = new();
        private readonly byte[] content = new byte[100_000];
        private readonly string sha1;

        public BadConnectionTests()
        {
            kept = Path.Combine(root, "kept");
            target = Path.Combine(root, "a.jar");
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            new Random(7).NextBytes(content);
            sha1 = Convert.ToHexStringLower(SHA1.HashData(content));
            server.Answers["good"] = r => r.ContinueAsync(content);
        }

        public void Dispose()
        {
            server.Dispose();
            network.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public async Task Server_that_never_answers_is_given_up_on()
        {
            server.Answers["quiet"] = r => r.StayQuietAsync();

            await FetchAsync("quiet", "good");

            AssertComplete();
            Assert.Equal(3, server.Asked.Count(a => a.Name == "quiet"));
        }

        [Fact]
        public async Task Server_that_stops_halfway_is_given_up_on_and_the_next_place_continues()
        {
            server.Answers["stalls"] = async r =>
            {
                await r.ContinueAsync(content, r.Start == 0 ? 40_000 : 0);
                await r.StayQuietAsync();
            };

            await FetchAsync("stalls", "good");

            AssertComplete();
            Assert.Equal(
                [("stalls", 0), ("stalls", 40_000), ("stalls", 40_000), ("good", 40_000)], server.Asked);
        }

        [Fact]
        public async Task Server_that_only_drips_is_given_up_on()
        {
            server.Answers["drips"] = async r =>
            {
                await r.SendAsync("HTTP/1.1 200 OK", content.Length, default);
                foreach (var one in content)
                {
                    await r.Stream.WriteAsync(new[] { one }, r.Stop);
                    await Task.Delay(50, r.Stop);
                }
            };

            await FetchAsync("drips", "good").WaitAsync(TimeSpan.FromSeconds(30));

            AssertComplete();
        }

        [Fact]
        public async Task Short_failure_is_tried_again()
        {
            server.Answers["busy"] = r => server.Asked.Count < 3
                ? r.SendAsync("HTTP/1.1 503 Service Unavailable", 0, default)
                : r.ContinueAsync(content);

            await FetchAsync("busy");

            AssertComplete();
            Assert.Equal(3, server.Asked.Count);
        }

        [Fact]
        public async Task Final_answer_is_not_tried_again()
        {
            await Assert.ThrowsAsync<DownloadFailedException>(() => FetchAsync("missing"));

            Assert.Single(server.Asked);
        }

        [Fact]
        public async Task Download_continues_for_as_long_as_it_gets_further()
        {
            server.Answers["short"] = r => r.ContinueAsync(content, 20_000);

            await FetchAsync("short");

            AssertComplete();
            Assert.Equal([0, 20_000, 40_000, 60_000, 80_000], server.Asked.Select(a => a.Start));
        }

        [Fact]
        public async Task Server_that_cannot_continue_gives_the_whole_file_again()
        {
            server.Answers["simple"] = r => r.SendAsync(
                "HTTP/1.1 200 OK", content.Length, content.AsMemory(0, r.Start == 0 ? 40_000 : content.Length));

            await FetchAsync("simple");

            AssertComplete();
            Assert.Equal([0, 40_000], server.Asked.Select(a => a.Start));
        }

        [Theory]
        [InlineData("HTTP/1.1 206 Partial Content", "Content-Range: bytes 5-99999/100000\r\n")]
        [InlineData("HTTP/1.1 416 Range Not Satisfiable", "")]
        public async Task Wrong_answer_to_continuing_starts_over(string status, string headers)
        {
            server.Answers["confused"] = r => server.Asked.Count switch
            {
                1 => r.ContinueAsync(content, 40_000),
                2 => r.SendAsync(status, 0, default, headers),
                _ => r.ContinueAsync(content),
            };

            await FetchAsync("confused");

            AssertComplete();
            Assert.Equal([0, 40_000, 0], server.Asked.Select(a => a.Start));
        }

        [Fact]
        public async Task Start_from_a_place_with_another_file_does_not_spoil_the_next_place()
        {
            server.Answers["other"] = r => r.ContinueAsync(new byte[100_000], r.Start == 0 ? 40_000 : 0);

            await FetchAsync("other", "good");

            AssertComplete();
            Assert.Equal([("good", 40_000), ("good", 0)], server.Asked.TakeLast(2));
        }

        [Fact]
        public async Task Next_try_continues_what_an_earlier_one_started()
        {
            server.Answers["cut"] = r => r.ContinueAsync(content, r.Start == 0 ? 40_000 : 0);
            await Assert.ThrowsAsync<DownloadFailedException>(() => FetchAsync("cut"));
            Assert.False(File.Exists(target));

            await FetchAsync("good");

            AssertComplete();
            Assert.Equal(("good", 40_000), server.Asked.Last());
        }

        [Fact]
        public async Task File_that_was_handed_back_is_not_fetched_again()
        {
            var downloads = Downloads();
            await FetchAsync(downloads, target, "good");
            downloads.Keep(target, sha1);
            Assert.False(File.Exists(target));

            await FetchAsync(downloads, target, "good");

            AssertComplete();
            Assert.Single(server.Asked);
        }

        [Fact]
        public async Task File_that_is_busy_for_a_moment_is_still_kept()
        {
            var file = Path.Combine(root, "busy");
            File.WriteAllText(file, "abc");
            const string hash = "a9993e364706816aba3e25717850c26c9cd0d89d";

            // Something in its place stops the move on every system, like a virus scanner does on Windows.
            var inTheWay = Directory.CreateDirectory(Path.Combine(kept, hash));
            var clearing = Task.Run(async () =>
            {
                await Task.Delay(300);
                inTheWay.Delete();
            });

            Downloads().Keep(file, hash);

            await clearing;
            Assert.Equal("abc", File.ReadAllText(inTheWay.FullName));
        }

        [Fact]
        public async Task Only_a_few_files_are_fetched_at_the_same_time()
        {
            var now = 0;
            var most = 0;
            var full = new TaskCompletionSource();
            server.Answers["counted"] = async r =>
            {
                var count = Interlocked.Increment(ref now);
                InterlockedMax(ref most, count);
                if (count == Limits.AtOnce)
                    full.TrySetResult();

                // Gives a fourth one the time to show up, which would be wrong.
                await full.Task.WaitAsync(r.Stop);
                await Task.Delay(50, r.Stop);
                Interlocked.Decrement(ref now);
                await r.ContinueAsync(content);
            };
            var downloads = Downloads();

            // All the same file, so this also shows that they don't get in each other's way.
            var targets = Enumerable.Range(0, 9).Select(i => Path.Combine(root, $"{i}.jar")).ToList();
            await Task.WhenAll(targets.Select(t => FetchAsync(downloads, t, "counted")));

            Assert.Equal(Limits.AtOnce, most);
            Assert.All(targets, t => Assert.Equal(content, File.ReadAllBytes(t)));
            Assert.Empty(Directory.GetFiles(kept));
        }

        [Fact]
        public async Task Cancelling_stops_right_away_and_keeps_what_there_is()
        {
            using var cancel = new CancellationTokenSource();
            server.Answers["stalls"] = async r =>
            {
                await r.ContinueAsync(content, 40_000);
                await r.StayQuietAsync();
            };
            var patient = new Downloads(
                [new WebHandler(network)], log, kept, Limits with { Silence = TimeSpan.FromMinutes(5) });
            var fetching = patient.FetchAsync(
                new LockedFile(sha1, [server.At("stalls")]), target, "a.jar", cancellation: cancel.Token);
            var part = new FileInfo(Path.Combine(kept, sha1));
            Assert.True(SpinWait.SpinUntil(
                () => { part.Refresh(); return part is { Exists: true, Length: 40_000 }; },
                TimeSpan.FromSeconds(10)));

            cancel.Cancel();

            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => fetching.WaitAsync(TimeSpan.FromSeconds(10)));
            part.Refresh();
            Assert.Equal(40_000, part.Length);
        }

        [Fact]
        public void Only_old_leftovers_are_cleaned_up()
        {
            Directory.CreateDirectory(kept);
            File.WriteAllText(Path.Combine(kept, "new"), "a");
            File.WriteAllText(Path.Combine(kept, "old"), "a");
            File.SetLastWriteTimeUtc(Path.Combine(kept, "old"), DateTime.UtcNow.AddDays(-31));

            Downloads().CleanUp();

            Assert.Equal("new", Path.GetFileName(Assert.Single(Directory.GetFiles(kept))));
        }

        private Downloads Downloads() => new([new WebHandler(network)], log, kept, Limits);

        private Task FetchAsync(params string[] names) => FetchAsync(Downloads(), target, names);

        private Task FetchAsync(Downloads downloads, string target, params string[] names) =>
            downloads.FetchAsync(
                new LockedFile(sha1, names.Select(server.At).ToList<Place>()), target, "a.jar");

        private void AssertComplete()
        {
            Assert.Equal(content, File.ReadAllBytes(target));
            Assert.Empty(Directory.GetFiles(kept));
        }

        private static void InterlockedMax(ref int most, int value)
        {
            for (var seen = most; seen < value; seen = most)
                Interlocked.CompareExchange(ref most, value, seen);
        }
    }
}
