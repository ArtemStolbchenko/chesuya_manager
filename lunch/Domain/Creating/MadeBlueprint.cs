using lunch.Languages;
using lunch.Models.Blueprints;
using lunch.Models.Games;
using System;
using System.Collections.Generic;
using System.Linq;

namespace lunch.Models.Creating
{
    /// <summary>What to make a blueprint from, and where.</summary>
    /// <param name="Id">The name of the blueprint's folder.</param>
    /// <param name="NeoForge">Its version. Null means vanilla.</param>
    /// <param name="SaveIn">The source it goes into, as the folder that holds "blueprints".</param>
    internal sealed record BlueprintWish(
        GameFolder From, string Id, string Name, string Minecraft, string? NeoForge, string SaveIn);

    /// <summary>How far making a blueprint is.</summary>
    /// <param name="What">Such as "Reading the mods".</param>
    internal sealed record MakeProgress(string What, int Finished, int Total);

    /// <summary>One part of the list of what ended up where.</summary>
    /// <param name="Title">Such as "Downloaded from Modrinth".</param>
    /// <param name="Advice">What it means and what to do, or null if there is nothing to do.</param>
    internal sealed record MadeSection(string Title, string? Advice, IReadOnlyList<string> Lines)
    {
        public string Heading => $"{Title} ({Lines.Count})";

        public string Text => string.Join(Environment.NewLine, Lines);

        public override string ToString() =>
            $"{Heading}\n{(Advice is null ? "" : Advice + "\n")}{string.Join('\n', Lines.Select(line => $"- {line}"))}";
    }

    /// <param name="Folder">Where it was saved.</param>
    /// <param name="ToCheck">What the author should look at before anyone else gets the blueprint.</param>
    /// <param name="Others">The rest of the list.</param>
    internal sealed record MadeBlueprint(
        string Folder,
        Blueprint Blueprint,
        IReadOnlyList<MadeSection> ToCheck,
        IReadOnlyList<MadeSection> Others)
    {
        public string Summary
        {
            get
            {
                var minecraft = Blueprint.Minecraft.Version;
                var versions = Blueprint.Loader is { } loader
                    ? Texts.Now.MinecraftWith(minecraft, "NeoForge", loader.Version)
                    : Texts.Now.MinecraftWithout(minecraft);

                return Blueprint.MemoryMb is { } memory
                    ? Texts.Now.MadeWithMemory(Blueprint.Name, Folder, versions, memory)
                    : Texts.Now.MadeWithUsualMemory(Blueprint.Name, Folder, versions, StartCommand.UsualMemoryMb);
            }
        }
    }
}
