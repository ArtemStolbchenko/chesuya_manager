using lunch.Models.Sources;
using lunch.Persistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace lunch.Models.Downloading
{
    /// <summary>A folder to search, with everything in it.</summary>
    /// <param name="HasOnlyGameFiles">
    /// False if there can also be large files of the player's own in it, so that only the likely
    /// ones should be looked at.
    /// </param>
    internal sealed record NearbyFolder(string Path, bool HasOnlyGameFiles);

    /// <summary>
    /// Knows where on this PC there may be files that a pack needs. The folders it names don't have
    /// to exist, because most players don't have every launcher.
    /// </summary>
    /// <param name="lunchFolder">The folder that holds everything lunch keeps on this PC.</param>
    /// <param name="appData">Windows' roaming folder for the data of programs.</param>
    internal sealed class NearbyFolders(string lunchFolder, string appData, Settings settings)
    {
        private static readonly string[] XmclGameFolders =
            ["mods", "resourcepacks", "shaderpacks", "versions", "libraries", "assets", "jre"];

        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

        /// <param name="troubles">Gets a line for everything that exists but can't be read.</param>
        public async Task<IReadOnlyList<NearbyFolder>> ListAsync(ICollection<string> troubles)
        {
            var folders = new List<NearbyFolder>
            {
                new(Path.Combine(lunchFolder, "shared"), true),
                new(Path.Combine(lunchFolder, "packs"), false),
            };

            folders.AddRange(ListSources(troubles));

            if ((await settings.ReadAsync().ConfigureAwait(false)).BlueprintFolder is { } blueprints)
                folders.Add(new(Path.Combine(blueprints, FolderSource.BlueprintsFolderName), true));

            folders.AddRange(ListXmcl(troubles));
            folders.Add(new(Path.Combine(appData, ".minecraft"), false));
            return folders;
        }

        /// <summary>
        /// Only the blueprints in the copies of repos. Git's own files are left alone, because
        /// reading them can get in the way of fetching.
        /// </summary>
        private List<NearbyFolder> ListSources(ICollection<string> troubles)
        {
            var sources = Path.Combine(lunchFolder, "sources");

            try
            {
                return
                [
                    .. from source in Directory.GetDirectories(sources)
                       from copy in Directory.GetDirectories(source)
                       select new NearbyFolder(Path.Combine(GitSource.FilesOf(copy), FolderSource.BlueprintsFolderName), true),
                ];
            }
            catch (DirectoryNotFoundException)
            {
                // Nothing was fetched yet.
                return [];
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                troubles.Add($"{sources}: {e.Message}");
                return [];
            }
        }

        /// <summary>Where XMCL usually keeps its game folders, or null if it isn't on this PC.</summary>
        public string? FindXmclInstances() =>
            ReadXmclRoot([]) is { } root && Path.Combine(root, "instances") is var instances && Directory.Exists(instances)
                ? instances
                : null;

        private string? ReadXmclRoot(ICollection<string> troubles) =>
            Read(Path.Combine(appData, "xmcl", "root"), text => text.Trim(), troubles);

        private IEnumerable<NearbyFolder> ListXmcl(ICollection<string> troubles)
        {
            var root = ReadXmclRoot(troubles);

            // Only the known folders, because the player can choose any place for XMCL's data.
            if (root is not null && Path.IsPathFullyQualified(root))
            {
                foreach (var name in XmclGameFolders)
                    yield return new(Path.Combine(root, name), true);

                yield return new(Path.Combine(root, "instances"), false);
            }

            var known = Read(
                Path.Combine(appData, "xmcl", "instances.json"),
                text => JsonSerializer.Deserialize<XmclInstances>(text, JsonOptions),
                troubles);

            foreach (var instance in known?.Instances ?? [])
            {
                if (instance is not null && Path.IsPathFullyQualified(instance))
                    yield return new(instance, false);
            }
        }

        private static T? Read<T>(string path, Func<string, T?> parse, ICollection<string> troubles)
            where T : class
        {
            try
            {
                using var stream = new FileStream(
                    path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                using var reader = new StreamReader(stream);
                return parse(reader.ReadToEnd());
            }
            catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
            {
                // XMCL isn't on this PC.
                return null;
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                troubles.Add($"{path}: {e.Message}");
                return null;
            }
        }

        private sealed record XmclInstances(IReadOnlyList<string?>? Instances);
    }
}
