using System.Collections.Generic;

namespace lunch.Models.Games
{
    /// <summary>
    /// A game that is ready to be started, as found by <see cref="GameFiles.FindAsync"/>. A loader
    /// changes the class path, main class and arguments. All paths are full paths.
    /// </summary>
    /// <param name="Type">Mojang's word for the kind of version, such as "release".</param>
    /// <param name="JavaArguments">With placeholders, which <see cref="StartCommand"/> fills in.</param>
    /// <param name="GameArguments">With placeholders too.</param>
    /// <param name="AssetIndex">The name of the list of assets, without ".json".</param>
    /// <param name="NativesFolder">May not exist yet. The game unpacks its own files there.</param>
    /// <param name="LibrariesFolder">Where a loader looks for its own files.</param>
    internal sealed record PreparedGame(
        string Version,
        string Type,
        string Java,
        IReadOnlyList<string> JavaArguments,
        IReadOnlyList<string> ClassPath,
        string MainClass,
        IReadOnlyList<string> GameArguments,
        string AssetsFolder,
        string AssetIndex,
        string NativesFolder,
        string LibrariesFolder);
}
