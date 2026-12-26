using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <summary>
    /// Prepares one exact Minecraft. In the pack's own folder:
    /// <code>
    /// &lt;version&gt;/&lt;version&gt;.json   Mojang's version file, see <see cref="MojangFiles.ReadVersion"/>
    /// &lt;version&gt;/&lt;version&gt;.jar    the game
    /// java.json                  Mojang's list of Java's files
    /// natives/                   what the game unpacks for itself while it runs
    /// loader/installer.jar       only with a loader, just like the next two
    /// loader/made.json           the hashes of what the installer made
    /// libraries/                 the loader, its libraries, and the changed game it made
    /// </code>
    /// Shared between packs:
    /// <code>
    /// libraries/&lt;path from the version file&gt;
    /// assets/indexes/&lt;its hash&gt;.json    not its id, because Mojang changes what is behind an id
    /// assets/objects/&lt;path from the index&gt;
    /// java/&lt;hash of java.json&gt;/bin/javaw.exe and the rest
    /// mappings/&lt;hash&gt;.txt        Mojang's lists of names, for installing loaders
    /// </code>
    /// </summary>
    internal sealed partial class GameFiles
    {
        public const string JavaListFileName = "java.json";

        private const int ChecksAtOnce = 8;

        private readonly string sharedFolder;
        private readonly Downloads downloads;
        private readonly EventLog eventLog;
        private readonly IReadOnlyList<ILoaderInstaller> loaders;
        private readonly IReadOnlyDictionary<string, LockedFile> javaLists;

        /// <param name="lunchFolder">The folder that holds everything lunch keeps on this PC.</param>
        /// <param name="loaders">One for each kind of loader that lunch can install.</param>
        /// <param name="javaLists">Replaces <see cref="JavaLists.ByComponent"/> in tests.</param>
        public GameFiles(
            string lunchFolder,
            Downloads downloads,
            EventLog eventLog,
            IEnumerable<ILoaderInstaller> loaders,
            IReadOnlyDictionary<string, LockedFile>? javaLists = null)
        {
            sharedFolder = Path.Combine(lunchFolder, "shared");
            this.downloads = downloads;
            this.eventLog = eventLog;
            this.loaders = loaders.ToList();
            this.javaLists = javaLists ?? JavaLists.ByComponent;
        }

        /// <summary>
        /// Whether lunch knows how to install this at all. <see cref="PrepareAsync"/> asks this too, but
        /// asking first saves a long download.
        /// </summary>
        /// <exception cref="GameFilesException">It doesn't.</exception>
        public void RejectUnknown(LockedVersion minecraft, LoaderVersion? loader)
        {
            if (loader is not null && InstallerOf(loader.Type).WhyRefused(minecraft.Version) is { } reason)
                throw new GameFilesException(reason);
        }

        /// <summary>
        /// Prepares this version in this folder, completely or not at all. Works in the background.
        /// Shared files that were already checked are kept after a failure, for the next try.
        /// </summary>
        /// <param name="folder">
        /// Must not exist yet, and has to be in an unfinished folder, because closing lunch halfway
        /// leaves a part of it. After any exception it is gone.
        /// </param>
        /// <param name="loader">Null means vanilla Minecraft.</param>
        /// <param name="pack">The id of the pack it is for.</param>
        /// <param name="progress">Told how many files are ready, and how many there are.</param>
        /// <param name="java">
        /// The list of Java's files, for a pack that already has one. Null means the one that this lunch
        /// uses for new packs.
        /// </param>
        /// <returns>The list of Java's files that was used.</returns>
        /// <exception cref="GameFilesException">lunch can't use this version.</exception>
        /// <exception cref="DownloadFailedException">A file can't be found anywhere.</exception>
        /// <exception cref="IOException">A file can't be saved.</exception>
        /// <exception cref="UnauthorizedAccessException">A file can't be saved.</exception>
        public Task<LockedFile> PrepareAsync(
            LockedVersion minecraft,
            string folder,
            LoaderVersion? loader = null,
            string? pack = null,
            Action<int, int>? progress = null,
            LockedFile? java = null) =>
            Task.Run(async () =>
            {
                try
                {
                    return await PrepareOrThrowAsync(minecraft, folder, loader, pack, progress, java);
                }
                catch
                {
                    TryDelete(folder);
                    throw;
                }
            });

        /// <summary>
        /// Finds everything that starting a prepared version needs. Never downloads or changes
        /// anything. Works in the background.
        /// </summary>
        /// <param name="folder">Where <see cref="PrepareAsync"/> prepared it.</param>
        /// <param name="versionSha1">The hash of its version file.</param>
        /// <param name="loader">The kind of loader, its version and the hash of its installer.</param>
        /// <exception cref="GameFilesException">Something is missing or was changed.</exception>
        /// <exception cref="IOException">A file can't be read.</exception>
        /// <exception cref="UnauthorizedAccessException">A file can't be read.</exception>
        public Task<PreparedGame> FindAsync(
            string version, string versionSha1, string folder, (string Type, string Version, string Sha1)? loader = null) =>
            Task.Run(() => loader is var (type, loaderVersion, sha1)
                ? FindWithLoader(version, versionSha1, folder, type, loaderVersion, sha1)
                : Find(version, versionSha1, folder).Game);

        private PreparedGame FindWithLoader(
            string versionId, string versionSha1, string folder, string type, string loaderVersion, string loaderSha1)
        {
            var (game, version) = Find(versionId, versionSha1, folder);
            var folders = LoaderFoldersIn(folder, versionId);

            if (HashOf(folders.Installer) != loaderSha1)
                throw Changed(folders.Installer);

            var plan = InstallerOf(type).Read(folders, loaderVersion, version);
            var own = plan.Libraries.Select(l => SystemPath(folders.Libraries, l)).ToList();

            var packed = plan.Packed.Select(p => p.Target).Where(t => !IsIn(folders.Work, t));

            if (own.Concat(packed).Concat(plan.Made).FirstOrDefault(f => !File.Exists(f)) is { } missing)
                throw Changed(missing);

            // Java can't have two versions of one library, and the loader needs its own.
            var replaced = plan.Libraries.Select(MavenPath.WithoutVersion).ToHashSet();
            var kept = version.Libraries
                .Where(l => !replaced.Contains(MavenPath.WithoutVersion(l.Path)))
                .Select(l => SystemPath(sharedFolder, "libraries", l.Path));

            return game with
            {
                ClassPath = [.. own, .. kept, folders.MinecraftJar],
                MainClass = plan.MainClass,
                JavaArguments = [.. game.JavaArguments, .. plan.JavaArguments],
                GameArguments = [.. game.GameArguments, .. plan.GameArguments],
                LibrariesFolder = folders.Libraries,
            };
        }

        private (PreparedGame Game, VersionFile Version) Find(string versionId, string versionSha1, string folder)
        {
            var versionPath = Path.Combine(folder, versionId, versionId + ".json");

            if (HashOf(versionPath) != versionSha1)
                throw Changed(versionPath);

            var version = MojangFiles.ReadVersion(versionPath);
            var assets = Path.Combine(sharedFolder, "assets");
            var classPath = version.Libraries
                .Select(library => SystemPath(sharedFolder, "libraries", library.Path))
                .Append(Path.Combine(folder, versionId, versionId + ".jar"))
                .ToList();

            // Taken from the pack and not from JavaLists, which a newer lunch may have changed.
            var javaList = Path.Combine(folder, JavaListFileName);
            var java = Path.Combine(sharedFolder, "java", HashOf(javaList), "bin", "javaw.exe");
            var assetIndex = Path.Combine(assets, "indexes", version.AssetIndex.Sha1 + ".json");

            if (classPath.Concat([javaList, java, assetIndex]).FirstOrDefault(f => !File.Exists(f)) is { } missing)
                throw Changed(missing);

            var game = new PreparedGame(
                version.Id,
                version.Type,
                java,
                version.JavaArguments,
                classPath,
                version.MainClass,
                version.GameArguments,
                assets,
                version.AssetIndex.Sha1,
                Path.Combine(folder, "natives"),
                Path.Combine(sharedFolder, "libraries"));
            return (game, version);
        }

        private ILoaderInstaller InstallerOf(string type) =>
            loaders.FirstOrDefault(l => l.Type == type)
                ?? throw new GameFilesException(
                    $"The pack needs a loader that this version of lunch doesn't know, called \"{type}\". Get a newer "
                        + "lunch and try again.");

        private LoaderFolders LoaderFoldersIn(string folder, string version) => new(
            Path.Combine(folder, "loader", "installer.jar"),
            Path.Combine(folder, version, version + ".jar"),
            Path.Combine(folder, "libraries"),
            Path.Combine(sharedFolder, "libraries"),
            Path.Combine(sharedFolder, "mappings"),
            Path.Combine(folder, "loader", "work"));

        /// <summary>Empty if the file is missing.</summary>
        private static string HashOf(string path)
        {
            if (!File.Exists(path))
                return "";

            using var stream = File.OpenRead(path);
            return Convert.ToHexStringLower(SHA1.HashData(stream));
        }

        /// <summary>With the separators of this PC, instead of the / in Mojang's files.</summary>
        private static string SystemPath(params string[] parts) =>
            Path.Combine(parts).Replace('/', Path.DirectorySeparatorChar);

        private static GameFilesException Changed(string path) =>
            new($"A file it needs is missing or was changed: \"{path}\".");

        private async Task<LockedFile> PrepareOrThrowAsync(
            LockedVersion minecraft,
            string folder,
            LoaderVersion? loader,
            string? pack,
            Action<int, int>? progress,
            LockedFile? javaList)
        {
            RejectUnknown(minecraft, loader);

            var versionFolder = Path.Combine(folder, minecraft.Version);
            var versionPath = Path.Combine(versionFolder, minecraft.Version + ".json");
            await downloads.FetchAsync(
                minecraft.File, versionPath, $"Mojang's version file for Minecraft {minecraft.Version}", pack);
            var version = MojangFiles.ReadVersion(versionPath);

            if (version.Id != minecraft.Version)
            {
                throw new GameFilesException(
                    $"The blueprint says Minecraft {minecraft.Version}, but its version file is for {version.Id}. Ask "
                        + "the blueprint's author to correct it.");
            }

            if (javaList is null && !javaLists.TryGetValue(version.JavaComponent, out javaList))
            {
                throw new GameFilesException(
                    $"Minecraft {version.Id} needs a Java that this version of lunch doesn't know, called "
                        + $"\"{version.JavaComponent}\". Get a newer lunch and try again.");
            }

            var javaListPath = Path.Combine(folder, JavaListFileName);
            await downloads.FetchAsync(javaList, javaListPath, "Mojang's list of Java's files", pack);

            var loaderFolders = LoaderFoldersIn(folder, version.Id);
            LoaderPlan? plan = null;

            if (loader is not null)
            {
                await downloads.FetchAsync(
                    loader.File, loaderFolders.Installer, $"The installer of {loader.Type} {loader.Version}", pack);
                plan = InstallerOf(loader.Type).Read(loaderFolders, loader.Version, version);
            }

            // Shared files get here first, so that a damaged one can be replaced in one step.
            var arriving = Directory.CreateDirectory(Path.Combine(folder, "arriving")).FullName;
            var assetIndexPath = Path.Combine(sharedFolder, "assets", "indexes", version.AssetIndex.Sha1 + ".json");

            if (!await IsSharedAsync(version.AssetIndex, assetIndexPath))
                await ShareAsync(version.AssetIndex, assetIndexPath, "Minecraft's list of assets", pack, arriving);

            var wanted = Shared(version.Libraries, "libraries", "Library")
                .Concat(Shared(MojangFiles.ReadAssets(assetIndexPath), "assets/objects", "Asset"))
                .Concat(Shared(MojangFiles.ReadJava(javaListPath), $"java/{javaList.Sha1}", "Java's file"))
                .Concat(plan?.Downloads ?? [])
                .DistinctBy(file => file.Target)
                .ToList();
            var total = wanted.Count + 1 + (plan?.Steps.Count ?? 0);
            var finished = 0;
            var counting = new Lock();

            void FinishOne()
            {
                lock (counting)
                    progress?.Invoke(++finished, total);
            }

            progress?.Invoke(0, total);
            var jarPath = Path.Combine(versionFolder, version.Id + ".jar");
            await downloads.FetchAsync(version.Jar, jarPath, $"Minecraft {version.Id}", pack);
            FinishOne();

            try
            {
                var missing = new ConcurrentQueue<WantedFile>();

                // Both stop everything after the first failure, and throw that one.
                await Parallel.ForEachAsync(
                    wanted,
                    new ParallelOptions { MaxDegreeOfParallelism = ChecksAtOnce },
                    async (file, stop) =>
                    {
                        if (await IsSharedAsync(file.File, file.Target, stop))
                            FinishOne();
                        else
                            missing.Enqueue(file);
                    });

                // All at once, because Downloads has its own limit and works best that way.
                await Parallel.ForEachAsync(
                    missing,
                    new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, missing.Count) },
                    async (file, stop) =>
                    {
                        await ShareAsync(file.File, file.Target, file.Name, pack, arriving, stop);
                        FinishOne();
                    });

                if (plan is not null)
                {
                    var java = Path.Combine(sharedFolder, "java", javaList.Sha1, "bin", "javaw.exe");
                    await InstallerOf(loader!.Type).InstallAsync(plan, java, FinishOne);
                    TryDelete(loaderFolders.Work);
                    SaveMade(plan, folder);
                }
            }
            catch
            {
                downloads.Keep(jarPath, version.Jar.Sha1);

                // The folder is about to be deleted, and with it everything that isn't shared.
                if (plan is not null)
                {
                    downloads.Keep(loaderFolders.Installer, loader!.File.Sha1);

                    foreach (var file in plan.Downloads.Where(f => IsIn(loaderFolders.Libraries, f.Target)))
                        downloads.Keep(file.Target, file.File.Sha1);
                }

                throw;
            }

            Directory.Delete(arriving, recursive: true);
            return javaList;
        }

        private IEnumerable<WantedFile> Shared(
            IReadOnlyList<GameFile> files, string folder, string what) =>
            files.Select(f => new WantedFile(f.File, SystemPath(sharedFolder, folder, f.Path), $"{what} {f.Path}"));

        private static bool IsIn(string folder, string path) =>
            path.StartsWith(folder + Path.DirectorySeparatorChar, StringComparison.Ordinal);

        private static async Task<bool> IsSharedAsync(
            LockedFile file, string target, CancellationToken cancellation = default)
        {
            if (!File.Exists(target))
                return false;

            await using var stream = File.OpenRead(target);
            return Convert.ToHexStringLower(await SHA1.HashDataAsync(stream, cancellation)) == file.Sha1;
        }

        /// <summary>Fetches a shared file, and replaces the damaged one if there is one.</summary>
        private async Task ShareAsync(
            LockedFile file,
            string target,
            string name,
            string? pack,
            string arriving,
            CancellationToken cancellation = default)
        {
            var wasDamaged = File.Exists(target);
            var arrived = Path.Combine(arriving, Guid.NewGuid().ToString("N"));
            await downloads.FetchAsync(file, arrived, name, pack, cancellation);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            await MoveIntoPlaceAsync(arrived, target);

            if (wasDamaged)
                eventLog.Warning($"{name} was damaged or changed, and was replaced with the right file.", pack, target);
        }

        /// <summary>
        /// Windows can refuse to move a file while a virus scanner is still looking at it, so this
        /// doesn't give up right away.
        /// </summary>
        private static async Task MoveIntoPlaceAsync(string arrived, string target)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    File.Move(arrived, target, overwrite: true);
                    return;
                }
                catch (Exception e) when (attempt < 20 && e is (IOException or UnauthorizedAccessException))
                {
                    await Task.Delay(100);
                }
            }
        }

        private static void TryDelete(string folder)
        {
            try
            {
                Directory.Delete(folder, recursive: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // If the install failed, all of it is removed later. Otherwise a few small files stay.
            }
        }
    }
}
