using lunch.Models.Blueprints;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Downloading
{
    /// <summary>
    /// Fetches files from one kind of place. It isn't told which hash is expected or where the
    /// file goes, because <see cref="Downloads"/> does all the checking.
    /// </summary>
    internal interface IPlaceHandler
    {
        /// <summary>If true, it is not tried anymore once it is clear that there is no internet.</summary>
        bool NeedsInternet { get; }

        bool Handles(Place place);

        /// <summary>
        /// Starts fetching. Any exception means that this place failed. Players see its message
        /// as the reason, so it has to be a full sentence. Only a
        /// <see cref="Internet.NetworkException"/> that says so is tried again.
        /// </summary>
        /// <param name="start">
        /// How many bytes are already there. A place that can't skip them gives the whole file.
        /// </param>
        /// <returns>The content, and whether it continues at <paramref name="start"/>.</returns>
        Task<(Stream Content, bool Continues)> OpenAsync(
            Place place, long start, CancellationToken cancellation);
    }
}
