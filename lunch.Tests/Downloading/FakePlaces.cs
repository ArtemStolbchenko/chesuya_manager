using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Tests.Downloading
{
    /// <summary>Handles web places without the internet. Places that weren't set up fail.</summary>
    internal sealed class FakePlaces : IPlaceHandler
    {
        /// <summary>Tries again like lunch does, but without waiting.</summary>
        public static DownloadLimits Quick { get; } =
            new(TimeSpan.FromSeconds(10), [TimeSpan.Zero, TimeSpan.Zero], 8);

        public Dictionary<string, string> Files { get; } = [];

        /// <summary>For places that do something else than give a file.</summary>
        public Dictionary<string, Func<Stream>> Answers { get; } = [];

        public Func<Task> Before { get; set; } = () => Task.CompletedTask;

        public ConcurrentQueue<string> Asked { get; } = [];

        public bool NeedsInternet => true;

        public static WebPlace At(string name) => new(new Uri($"https://test/{name}"));

        public bool Handles(Place place) => place is WebPlace;

        public async Task<(Stream Content, bool Continues)> OpenAsync(
            Place place, long start, CancellationToken cancellation)
        {
            var name = ((WebPlace)place).Url.AbsolutePath[1..];
            Asked.Enqueue(name);
            await Before();

            if (Answers.TryGetValue(name, out var answer))
                return (answer(), false);

            return Files.TryGetValue(name, out var text)
                ? (new MemoryStream(Encoding.UTF8.GetBytes(text)), false)
                : throw new IOException("Server down.");
        }
    }
}
