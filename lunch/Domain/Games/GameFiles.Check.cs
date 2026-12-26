using lunch.Languages;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <summary>Checking a prepared version.</summary>
    internal sealed partial class GameFiles
    {
        /// <summary>
        /// Reads every file of a prepared version, and gives the full paths of those that are missing or
        /// damaged. If one of them says which others there are, those can't be checked and aren't in the
        /// list. Changes nothing. Works in the background.
        /// </summary>
        /// <param name="folder">Where <see cref="PrepareAsync"/> prepared it.</param>
        /// <param name="versionSha1">The hash of its version file.</param>
        /// <param name="loader">The kind of loader, its version and the hash of its installer.</param>
        /// <param name="javaSha1">The hash of the list of Java's files, or null if that isn't known.</param>
        /// <exception cref="GameFilesException">The files are right, but this lunch can't use them.</exception>
        /// <exception cref="IOException">A file can't be read.</exception>
        /// <exception cref="UnauthorizedAccessException">A file can't be read.</exception>
        public Task<IReadOnlyList<string>> CheckAsync(
            string version,
            string versionSha1,
            string folder,
            (string Type, string Version, string Sha1)? loader,
            string? javaSha1) =>
            Task.Run(() => Check(version, versionSha1, folder, loader, javaSha1));

        private IReadOnlyList<string> Check(
            string versionId,
            string versionSha1,
            string folder,
            (string Type, string Version, string Sha1)? loader,
            string? javaSha1)
        {
            var versionPath = Path.Combine(folder, versionId, versionId + ".json");

            if (HashOf(versionPath) != versionSha1)
                return [versionPath];

            var version = MojangFiles.ReadVersion(versionPath);
            var assetIndex = Path.Combine(sharedFolder, "assets", "indexes", version.AssetIndex.Sha1 + ".json");
            var javaList = Path.Combine(folder, JavaListFileName);
            var javaListSha1 = HashOf(javaList);
            var folders = LoaderFoldersIn(folder, versionId);
            var lists = new List<string>();

            if (HashOf(assetIndex) != version.AssetIndex.Sha1)
                lists.Add(assetIndex);

            if (javaListSha1.Length == 0 || (javaSha1 is not null && javaListSha1 != javaSha1))
                lists.Add(javaList);

            if (loader is var (_, _, installerSha1) && HashOf(folders.Installer) != installerSha1)
                lists.Add(folders.Installer);

            if (lists.Count > 0)
                return lists;

            var files = Shared(version.Libraries, "libraries", Texts.Now.LibraryFile)
                .Concat(Shared(MojangFiles.ReadAssets(assetIndex), "assets/objects", Texts.Now.AssetFile))
                .Concat(Shared(MojangFiles.ReadJava(javaList), $"java/{javaListSha1}", Texts.Now.JavaFile))
                .Select(f => (f.Target, f.File.Sha1))
                .Append((folders.MinecraftJar, version.Jar.Sha1));

            if (loader is var (type, loaderVersion, _))
            {
                if (ReadMade(folder) is not { } made)
                    return [MadePath(folder)];

                // The tools in the shared folder were only needed to install it.
                var plan = InstallerOf(type).Read(folders, loaderVersion, version);
                files = files
                    .Concat(plan.Downloads
                        .Where(f => IsIn(folders.Libraries, f.Target))
                        .Select(f => (f.Target, f.File.Sha1)))
                    .Concat(made.Select(f => (SystemPath(folder, f.Key), f.Value)));
            }

            var wrong = new ConcurrentQueue<string>();
            var reading = new ParallelOptions { MaxDegreeOfParallelism = ChecksAtOnce };

            try
            {
                Parallel.ForEach(files, reading, file =>
                {
                    var (path, sha1) = file;

                    if (HashOf(path) != sha1)
                        wrong.Enqueue(path);
                });
            }
            catch (AggregateException e) when (e.InnerExceptions.All(i => i is IOException or UnauthorizedAccessException))
            {
                throw new IOException(e.InnerExceptions[0].Message, e);
            }

            return [.. wrong.Order(StringComparer.Ordinal)];
        }

        /// <summary>
        /// Saves the hashes of what a loader's installer made or had in it, because the installer doesn't
        /// say all of them itself.
        /// </summary>
        private static void SaveMade(LoaderPlan plan, string folder)
        {
            var files = plan.Packed
                .Select(p => p.Target)
                .Where(target => !IsIn(plan.Folders.Work, target))
                .Concat(plan.Made)
                .Distinct()
                .ToDictionary(path => Path.GetRelativePath(folder, path).Replace('\\', '/'), HashOf);
            File.WriteAllBytes(MadePath(folder), JsonSerializer.SerializeToUtf8Bytes(files));
        }

        /// <summary>Null if the list is missing or damaged.</summary>
        private static Dictionary<string, string>? ReadMade(string folder)
        {
            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllBytes(MadePath(folder)));
            }
            catch (Exception e) when (e is JsonException or FileNotFoundException or DirectoryNotFoundException)
            {
                return null;
            }
        }

        private static string MadePath(string folder) => Path.Combine(folder, "loader", "made.json");
    }
}
