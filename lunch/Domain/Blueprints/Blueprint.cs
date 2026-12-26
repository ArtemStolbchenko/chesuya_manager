using System;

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
        int? MemoryMb);

    /// <summary>An exact version, and the one file it must be installed from.</summary>
    internal record LockedVersion(string Version, Uri Url, string Sha1);

    internal sealed record LoaderVersion(string Type, string Version, Uri Url, string Sha1)
        : LockedVersion(Version, Url, Sha1);
}
