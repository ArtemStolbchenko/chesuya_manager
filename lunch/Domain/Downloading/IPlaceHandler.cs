using lunch.Models.Blueprints;
using System.IO;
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
        /// as the reason, so it has to be a full sentence.
        /// </summary>
        Task<Stream> OpenAsync(Place place);
    }
}
