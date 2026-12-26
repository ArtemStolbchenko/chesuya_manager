using lunch.Models.Blueprints;
using lunch.Models.Internet;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Downloading
{
    /// <summary>The default handler: downloads a plain web address as it is.</summary>
    internal sealed class WebHandler(Network network) : IPlaceHandler
    {
        public bool NeedsInternet => true;

        public bool Handles(Place place) => place is WebPlace;

        public Task<(Stream Content, bool Continues)> OpenAsync(
            Place place, long start, CancellationToken cancellation) =>
            network.OpenAsync(((WebPlace)place).Url, start, cancellation);
    }
}
