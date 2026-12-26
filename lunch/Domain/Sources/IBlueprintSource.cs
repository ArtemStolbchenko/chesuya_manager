using System.Collections.Generic;
using System.Threading.Tasks;

namespace lunch.Models.Sources
{
    /// <summary>
    /// Where blueprints come from. A source reads its own settings, such as which folder to use,
    /// and does its work in the background.
    /// </summary>
    internal interface IBlueprintSource
    {
        bool NeedsInternet { get; }

        /// <summary>
        /// The blueprints as they were the last time, without waiting for the internet. Null if
        /// that isn't known, or if <see cref="ListAsync"/> is just as fast.
        /// </summary>
        Task<SourceListing?> ListKnownAsync();

        /// <summary>
        /// Every blueprint in the source as it is now, including broken ones. Empty if there are
        /// none, or if the source isn't set up yet.
        /// </summary>
        /// <exception cref="SourceUnavailableException">The source itself can't be read.</exception>
        Task<SourceListing> ListAsync();
    }

    /// <param name="Note">What players should know about the list, such as that it is old.</param>
    internal sealed record SourceListing(IReadOnlyList<ListedBlueprint> Blueprints, string? Note = null);
}
