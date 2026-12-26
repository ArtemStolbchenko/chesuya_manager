using lunch.Languages;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <summary>
    /// Installs NeoForge for Minecraft 1.20.1. That one was published as "forge", with versions such
    /// as 1.20.1-47.1.106. All later ones are called "neoforge" and have versions such as 21.1.95.
    /// </summary>
    /// <param name="run">Replaces <see cref="StartCommand.RunHiddenAsync"/> in tests.</param>
    internal sealed class NeoForge(Func<StartCommand, Task<ToolResult>>? run = null) : ILoaderInstaller
    {
        public const string LoaderType = "neoforge";

        private const string Minecraft = "1.20.1";

        private readonly Func<StartCommand, Task<ToolResult>> run = run ?? (command => command.RunHiddenAsync());

        public string Type => LoaderType;

        public string? WhyRefused(string minecraftVersion) => minecraftVersion == Minecraft
            ? null
            : Texts.Now.NeoForgeOnlyFor(Minecraft, minecraftVersion);

        public Uri InstallerAddress(string minecraftVersion, string loaderVersion)
        {
            var version = Uri.EscapeDataString($"{minecraftVersion}-{loaderVersion}");
            return new Uri(
                $"https://maven.neoforged.net/releases/net/neoforged/forge/{version}/forge-{version}-installer.jar");
        }

        public LoaderPlan Read(LoaderFolders folders, string loaderVersion, VersionFile minecraft)
        {
            var plan = InstallerJar.Read(folders, Texts.Now.NeoForgeInstaller, minecraft);
            var changedGame = MavenPath.Of($"net.neoforged:forge:{Minecraft}-{loaderVersion}:client");

            return plan.Made.Contains(LoaderFolders.At(folders.Libraries, changedGame))
                ? plan
                : throw new GameFilesException(Texts.Now.WrongInstaller(loaderVersion));
        }

        public Task InstallAsync(LoaderPlan plan, string java, Action stepDone) =>
            InstallerJar.InstallAsync(plan, java, run, stepDone);
    }
}
