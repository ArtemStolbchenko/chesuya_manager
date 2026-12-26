using lunch.Languages;
using System;

namespace lunch.Models.Blueprints
{
    /// <summary>The message is written for players and can be shown as it is.</summary>
    internal sealed class InvalidBlueprintException(string blueprintId, string problem, Exception? cause = null)
        : Exception(Texts.Now.BlueprintUnusable(blueprintId, problem), cause);
}
