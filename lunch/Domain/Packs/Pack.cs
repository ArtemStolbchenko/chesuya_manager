using System.Collections.Generic;
using System.IO;

namespace lunch.Models.Packs
{
    /// <summary>A modpack installed on this PC, with the player's worlds and changes.</summary>
    /// <param name="Folder">The full path of the folder that holds pack.json.</param>
    internal sealed record Pack(string Folder, PackRecord Record)
    {
        public const string RecordFileName = "pack.json";
        public const string GameFolderName = "game";
        public const string VersionsFolderName = "versions";

        /// <summary>The same as the id of the blueprint it was installed from.</summary>
        public string Id => Path.GetFileName(Folder);

        /// <summary>Mods, config, worlds and everything else the game reads and writes.</summary>
        public string GameFolder => Path.Combine(Folder, GameFolderName);

        /// <summary>This pack's own Minecraft, as prepared by GameFiles.</summary>
        public string VersionsFolder => Path.Combine(Folder, VersionsFolderName);

        /// <summary>Why the player can't play it, or null if they can.</summary>
        public string? Problem => Record.HasMinecraft
            ? null
            : "This pack can't be played, because an older lunch installed it without Minecraft. Move its folder "
                + $"\"{Folder}\" somewhere else, press Look again, and install it again. Any worlds you want to keep "
                + "are in \"game\", \"saves\" in the folder you moved.";
    }

    /// <summary>
    /// What lunch installed, as saved in pack.json. A new property needs a default value, or
    /// packs that were installed earlier count as damaged.
    /// </summary>
    /// <param name="Loader">Null means vanilla Minecraft.</param>
    /// <param name="MemoryMb">Null means the blueprint didn't say.</param>
    /// <param name="Files">Every file lunch put in the game folder. All others are the player's.</param>
    /// <param name="HasMinecraft">False for packs from before lunch installed the game itself.</param>
    internal sealed record PackRecord(
        string Name,
        PackVersion Minecraft,
        PackLoader? Loader,
        int? MemoryMb,
        IReadOnlyList<PackFile> Files,
        bool HasMinecraft = false);

    /// <param name="Sha1">The hash of the one file this version is installed from.</param>
    internal sealed record PackVersion(string Version, string Sha1);

    internal sealed record PackLoader(string Type, string Version, string Sha1);

    /// <param name="Path">Inside the game folder, with / between folders.</param>
    /// <param name="Sha1">In lower case, of the file as lunch wrote it.</param>
    internal sealed record PackFile(string Path, string Sha1);
}
