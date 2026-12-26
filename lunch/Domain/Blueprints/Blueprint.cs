using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace lunch.Models.Blueprints
{
    /// <summary>
    /// A modpack as listed in a source, before it is installed. Only
    /// <see cref="BlueprintReader"/> should create one, so that it is always checked.
    /// </summary>
    /// <param name="Id">The blueprint's folder name.</param>
    /// <param name="Loader">Null means vanilla Minecraft.</param>
    /// <param name="MemoryMb">Null means the blueprint doesn't say.</param>
    internal sealed record Blueprint(
        string Id,
        string Name,
        string Description,
        LockedVersion Minecraft,
        LoaderVersion? Loader,
        IReadOnlyList<Download> Downloads,
        int? MemoryMb);

    /// <summary>An exact version, and the one file it must be installed from.</summary>
    internal record LockedVersion(string Version, LockedFile File);

    internal sealed record LoaderVersion(string Type, string Version, LockedFile File)
        : LockedVersion(Version, File);

    /// <param name="Path">Where the file goes inside the pack, with / between folders.</param>
    internal sealed record Download(string Path, LockedFile File);

    /// <summary>One exact file, whichever place it comes from.</summary>
    /// <param name="From">Never empty in a blueprint. In the order in which the places should be tried.</param>
    internal sealed record LockedFile(string Sha1, IReadOnlyList<Place> From);

    /// <remarks>Packs save their places in pack.json, so each kind needs a name there that never changes.</remarks>
    [JsonDerivedType(typeof(WebPlace), "web")]
    [JsonDerivedType(typeof(UnknownPlace), "unknown")]
    internal abstract record Place
    {
        /// <summary>What to call it in messages to the player.</summary>
        [JsonIgnore]
        public abstract string Description { get; }
    }

    /// <summary>A plain web address, always https.</summary>
    internal sealed record WebPlace(Uri Url) : Place
    {
        [JsonIgnore]
        public override string Description => Url.AbsoluteUri;
    }

    /// <summary>
    /// A place this version of lunch can't use. It is kept so that the player can be
    /// told what was skipped.
    /// </summary>
    internal sealed record UnknownPlace(string Type) : Place
    {
        [JsonIgnore]
        public override string Description => $"\"{Type}\"";
    }
}
