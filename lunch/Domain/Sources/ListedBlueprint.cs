using lunch.Models.Blueprints;
using System.IO;

namespace lunch.Models.Sources
{
    /// <summary>One folder under "blueprints" in a source.</summary>
    /// <param name="Folder">The full path of the folder that holds blueprint.json.</param>
    internal abstract record ListedBlueprint(string Folder)
    {
        public string Id => Path.GetFileName(Folder);
    }

    internal sealed record UsableBlueprint(string Folder, Blueprint Blueprint) : ListedBlueprint(Folder);

    /// <param name="Problem">Why it can't be used, written for players.</param>
    internal sealed record BrokenBlueprint(string Folder, string Problem) : ListedBlueprint(Folder);
}
