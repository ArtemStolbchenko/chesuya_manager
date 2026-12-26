using lunch.Models.Blueprints;
using System.Collections.Generic;
using System.IO;
using System.Text.Json.Serialization;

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

        /// <summary>Copies of the worlds, from before an update to another Minecraft or loader.</summary>
        public string BackupsFolder => Path.Combine(Folder, "backups");

        /// <summary>Why the player can't play it, or null if they can.</summary>
        public string? Problem => Missing is not { } missing
            ? null
            : $"This pack can't be played, because an older lunch installed it without {missing}. Move its folder "
                + $"\"{Folder}\" somewhere else, press Look again, and install it again. Its worlds stay in the "
                + "folder you moved, under \"game\\saves\".";

        private string? Missing => Record switch
        {
            { HasMinecraft: false } => "Minecraft",
            { Loader: { } loader, HasLoader: false } => $"its loader, {loader.Type}",
            _ => null,
        };
    }

    /// <summary>
    /// What lunch installed, as saved in pack.json. A new property needs a default value, or
    /// packs that were installed earlier count as damaged.
    /// </summary>
    /// <param name="Loader">Null means vanilla Minecraft.</param>
    /// <param name="MemoryMb">Null means the blueprint didn't say.</param>
    /// <param name="Files">
    /// Every file the blueprint has, as of the install or last update. All others are the player's.
    /// </param>
    /// <param name="HasMinecraft">False for packs from before lunch installed the game itself.</param>
    /// <param name="HasLoader">
    /// False for packs without a loader, and for packs from before lunch installed loaders.
    /// </param>
    /// <param name="Java">
    /// The hash of Mojang's list of Java's files. Null for packs from before lunch could repair them.
    /// </param>
    /// <param name="Places">
    /// Where the files can be downloaded, by hash, so that a pack can be repaired when its blueprint has
    /// changed or is gone. Files that came with the blueprint have none.
    /// </param>
    internal sealed record PackRecord(
        string Name,
        PackVersion Minecraft,
        PackLoader? Loader,
        int? MemoryMb,
        IReadOnlyList<PackFile> Files,
        bool HasMinecraft = false,
        bool HasLoader = false,
        string? Java = null,
        IReadOnlyDictionary<string, IReadOnlyList<Place>>? Places = null);

    /// <param name="Sha1">The hash of the one file this version is installed from.</param>
    internal sealed record PackVersion(string Version, string Sha1);

    internal sealed record PackLoader(string Type, string Version, string Sha1);

    /// <param name="Path">Inside the game folder, with / between folders.</param>
    /// <param name="Sha1">In lower case, of the file as the blueprint has it.</param>
    /// <param name="IsPlayers">
    /// True if an update found that the player has their own file here, or deleted a setting. lunch must
    /// not replace, restore or remove that.
    /// </param>
    internal sealed record PackFile(
        string Path,
        string Sha1,
        [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)] bool IsPlayers = false);
}
