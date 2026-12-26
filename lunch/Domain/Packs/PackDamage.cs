using System.Collections.Generic;

namespace lunch.Models.Packs
{
    /// <summary>What is missing or damaged in a pack. Never empty.</summary>
    /// <param name="Game">The full paths of files of Minecraft, its loader or Java.</param>
    /// <param name="Mods">What has to change to bring back mods, texture packs and shader packs.</param>
    internal sealed record PackDamage(IReadOnlyList<string> Game, IReadOnlyList<FileChange> Mods)
    {
        /// <summary>The player may have removed a mod on purpose, so that must not lock them out.</summary>
        public bool CanPlayAnyway => Game.Count == 0;
    }
}
