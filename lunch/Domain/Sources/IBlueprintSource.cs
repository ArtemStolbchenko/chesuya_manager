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
        /// Every blueprint in the source, including broken ones. Empty if there are none, or if
        /// the source isn't set up yet.
        /// </summary>
        /// <exception cref="SourceUnavailableException">The source itself can't be read.</exception>
        Task<IReadOnlyList<ListedBlueprint>> ListAsync();
    }
}
