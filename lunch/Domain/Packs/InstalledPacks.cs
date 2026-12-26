using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Sources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Packs
{
    /// <summary>
    /// The packs on this PC. Does its file work in the background, and reports what it did and
    /// what went wrong to the event log.
    /// </summary>
    internal sealed partial class InstalledPacks
    {
        private const string LockExtension = ".lock";

        // Which downloads an unfinished pack is waiting for. A finished pack doesn't need it.
        private const string WantedFileName = "downloads.json";

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
            WriteIndented = true,
        };

        private readonly string packsFolder;
        private readonly string unfinishedFolder;
        private readonly EventLog eventLog;
        private readonly Downloads downloads;
        private readonly GameFiles gameFiles;
        private readonly Func<string, Stream> createFile;
        private readonly Action<string, string, bool> moveFile;
        private readonly Func<StartCommand, Task<int>> run;

        /// <param name="lunchFolder">The folder that holds everything lunch keeps on this PC.</param>
        /// <param name="createFile">
        /// Replaces how the files that aren't downloaded are created, to test a full disk.
        /// </param>
        /// <param name="moveFile">
        /// Replaces <see cref="FileSwap.Move"/>, to test files in use and closing lunch halfway.
        /// </param>
        /// <param name="run">Replaces <see cref="StartCommand.RunAsync"/> in tests.</param>
        public InstalledPacks(
            string lunchFolder,
            EventLog eventLog,
            Downloads downloads,
            GameFiles gameFiles,
            Func<string, Stream>? createFile = null,
            Action<string, string, bool>? moveFile = null,
            Func<StartCommand, Task<int>>? run = null)
        {
            packsFolder = Path.Combine(lunchFolder, "packs");
            unfinishedFolder = Path.Combine(lunchFolder, "unfinished");
            this.eventLog = eventLog;
            this.downloads = downloads;
            this.gameFiles = gameFiles;
            this.createFile = createFile ?? CreateFile;
            this.moveFile = moveFile ?? FileSwap.Move;
            this.run = run ?? (command => command.RunAsync());
        }

        /// <summary>Every installed pack. Needs neither the source nor the internet.</summary>
        public Task<IReadOnlyList<Pack>> ListAsync() => Task.Run(List);

        /// <summary>
        /// Installs a blueprint completely or not at all. Returns null if that failed, after
        /// reporting why.
        /// </summary>
        /// <param name="progress">Told about the downloads, if the blueprint has any.</param>
        public Task<Pack?> InstallAsync(UsableBlueprint listed, IProgress<InstallProgress>? progress = null) =>
            Task.Run(() => TryInstallAsync(listed, progress));

        /// <summary>Removes what is left of installs that were cut off, such as by closing lunch.</summary>
        public Task CleanUpAsync() => Task.Run(CleanUp);

        private IReadOnlyList<Pack> List()
        {
            try
            {
                return Directory.EnumerateDirectories(packsFolder)
                    .Order(StringComparer.OrdinalIgnoreCase)
                    .Select(Read)
                    .OfType<Pack>()
                    .ToList();
            }
            catch (DirectoryNotFoundException)
            {
                // Nothing was installed yet.
                return [];
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                eventLog.Problem(
                    "The installed packs can't be read. Check that lunch may open their folder, and restart "
                        + $"lunch. Reason: {e.Message}",
                    file: packsFolder);
                return [];
            }
        }

        private Pack? Read(string folder) => RecoverUpdate(folder) ? ReadRecord(folder) : null;

        private Pack? ReadRecord(string folder)
        {
            var path = Path.Combine(folder, Pack.RecordFileName);

            try
            {
                using var stream = new FileStream(
                    path, FileMode.Open, FileAccess.Read, FileShare.Read | FileShare.Delete);
                var pack = new Pack(
                    folder,
                    JsonSerializer.Deserialize<PackRecord>(stream, JsonOptions)
                        ?? throw new JsonException("The file is empty."));

                if (pack.Problem is { } problem)
                    eventLog.Warning(problem, pack: pack.Id, file: folder);

                return pack;
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                eventLog.Warning(
                    "This pack can't be used, because its list of files is missing or damaged. Nothing in its "
                        + $"folder was changed, so its worlds are still there. Reason: {e.Message}",
                    pack: Path.GetFileName(folder),
                    file: path);
                return null;
            }
        }

        private async Task<Pack?> TryInstallAsync(UsableBlueprint listed, IProgress<InstallProgress>? progress)
        {
            var name = listed.Blueprint.Name;

            try
            {
                var pack = await InstallOrThrowAsync(listed, progress);
                eventLog.Info($"{name} was installed.", pack: listed.Id);
                return pack;
            }
            catch (InstallFailedException e)
            {
                eventLog.Problem($"{name} wasn't installed. {e.Message}", pack: listed.Id, file: e.File);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                eventLog.Problem(
                    $"{name} wasn't installed. {WriteAdvice} Reason: {e.Message}", pack: listed.Id);
            }

            return null;
        }

        private async Task<Pack> InstallOrThrowAsync(UsableBlueprint listed, IProgress<InstallProgress>? progress)
        {
            var blueprint = listed.Blueprint;
            var folder = Path.Combine(packsFolder, listed.Id);

            RejectExisting(folder);
            RejectUnknownGame(blueprint);

            // Other lunch windows leave the folder alone while the lock is held. Windows and
            // Linux both release it when lunch is closed or crashes.
            Directory.CreateDirectory(unfinishedFolder);
            var unfinished = Path.Combine(unfinishedFolder, Guid.NewGuid().ToString("N"));
            using var inUse = Lock(unfinished);

            try
            {
                var gameFolder = Directory.CreateDirectory(Path.Combine(unfinished, Pack.GameFolderName)).FullName;
                var files = new List<PackFile>();
                CopyBundled(
                    new DirectoryInfo(Path.Combine(listed.Folder, BlueprintReader.FilesFolderName)),
                    gameFolder,
                    "",
                    files);
                RejectFilesUsedAsFolders(blueprint.Downloads, files);

                if (blueprint.Downloads.Count > 0)
                {
                    var wanted = Path.Combine(unfinished, WantedFileName);
                    Save(FilesOf(blueprint.Downloads).ToList(), wanted);
                    await DownloadAsync(blueprint.Downloads, gameFolder, listed.Id, progress);
                    files.AddRange(FilesOf(blueprint.Downloads));
                }

                var java = await PrepareGameAsync(
                    blueprint.Minecraft,
                    blueprint.Loader,
                    null,
                    Path.Combine(unfinished, Pack.VersionsFolderName),
                    listed.Id,
                    progress);

                var record = new PackRecord(
                    blueprint.Name,
                    MinecraftOf(blueprint),
                    LoaderOf(blueprint),
                    blueprint.MemoryMb,
                    files,
                    HasMinecraft: true,
                    HasLoader: blueprint.Loader is not null,
                    Java: java.Sha1,
                    Places: PlacesOf(blueprint, java));
                Save(record, Path.Combine(unfinished, Pack.RecordFileName));

                Directory.CreateDirectory(packsFolder);
                MoveIntoPlace(unfinished, folder);
                DeleteWantedList(folder);
                return new Pack(folder, record);
            }
            finally
            {
                // Both do nothing after a successful move. What can't be deleted now is tried again
                // at the next start.
                KeepDownloads(unfinished);
                TryDelete(unfinished);
            }
        }

        private static void RejectExisting(string folder)
        {
            if (File.Exists(Path.Combine(folder, Pack.RecordFileName)))
                throw new InstallFailedException("It is already installed.", folder);

            if (Path.Exists(folder))
            {
                throw new InstallFailedException(
                    "There already is something else in the place where it should go. Move that somewhere "
                        + "else and try again. If it was a pack before, its worlds may still be in it.",
                    folder);
            }
        }

        /// <param name="path">Where the folder is inside the pack, ending in / unless empty.</param>
        private void CopyBundled(DirectoryInfo source, string target, string path, List<PackFile> files)
        {
            RejectLink(source, path);

            // A blueprint doesn't need to have bundled files.
            if (path.Length == 0 && !source.Exists)
                return;

            foreach (var item in Reading(path, () => source.GetFileSystemInfos()))
            {
                var itemPath = path + item.Name;
                var itemTarget = Path.Combine(target, item.Name);

                if (item is DirectoryInfo folder)
                {
                    Writing(itemPath, () => Directory.CreateDirectory(itemTarget));
                    CopyBundled(folder, itemTarget, itemPath + "/", files);
                }
                else
                {
                    RejectLink(item, itemPath);
                    files.Add(new PackFile(itemPath, Copy(item.FullName, itemTarget, itemPath)));
                }
            }
        }

        /// <summary>
        /// The blueprint was checked for links when it was read, but may have changed since.
        /// </summary>
        private static void RejectLink(FileSystemInfo item, string path)
        {
            if (Reading(path, () => item.LinkTarget) is not null)
            {
                throw new InstallFailedException(
                    "One of the blueprint's files is a link, and only normal files and folders are allowed. "
                        + "Ask the blueprint's author to replace it.",
                    $"{BlueprintReader.FilesFolderName}/{path}");
            }
        }

        /// <summary>
        /// Reading a blueprint accepts a file "mods" next to "mods/a.jar", but no disk can hold both.
        /// </summary>
        private static void RejectFilesUsedAsFolders(IReadOnlyList<Download> wanted, IReadOnlyList<PackFile> bundled)
        {
            var paths = wanted.Select(d => d.Path).Concat(bundled.Select(f => f.Path)).ToList();
            var files = paths.ToHashSet(StringComparer.OrdinalIgnoreCase);

            foreach (var path in paths)
            {
                for (var end = path.LastIndexOf('/'); end > 0; end = path.LastIndexOf('/', end - 1))
                {
                    if (files.Contains(path[..end]))
                    {
                        throw new InstallFailedException(
                            $"The blueprint has a file \"{path[..end]}\", and also needs a folder with that name "
                                + $"for \"{path}\". Ask the blueprint's author to rename one of them.",
                            path[..end]);
                    }
                }
            }
        }

        private void RejectUnknownGame(Blueprint blueprint)
        {
            try
            {
                gameFiles.RejectUnknown(blueprint.Minecraft, blueprint.Loader);
            }
            catch (GameFilesException e)
            {
                throw new InstallFailedException(e.Message, cause: e);
            }
        }

        /// <param name="java">See <see cref="GameFiles.PrepareAsync"/>.</param>
        private async Task<LockedFile> PrepareGameAsync(
            LockedVersion minecraft,
            LoaderVersion? loader,
            LockedFile? java,
            string folder,
            string packId,
            IProgress<InstallProgress>? progress)
        {
            try
            {
                return await gameFiles.PrepareAsync(
                    minecraft,
                    folder,
                    loader,
                    packId,
                    (finished, total) => progress?.Report(new InstallProgress(finished, total, IsMinecraft: true)),
                    java);
            }
            catch (Exception e) when (e is GameFilesException or DownloadFailedException)
            {
                throw new InstallFailedException(e.Message, cause: e);
            }
        }

        /// <summary>Fetches everything, or stops at the first failure and throws that.</summary>
        private async Task DownloadAsync(
            IReadOnlyList<Download> wanted, string gameFolder, string packId, IProgress<InstallProgress>? progress)
        {
            using var stop = new CancellationTokenSource();
            var reporting = new Lock();
            var finished = 0;
            InstallFailedException? failure = null;

            progress?.Report(new InstallProgress(0, wanted.Count));
            await Task.WhenAll(wanted.Select(FetchAsync));

            if (failure is not null)
                throw failure;

            async Task FetchAsync(Download download)
            {
                var (path, file) = download;

                try
                {
                    await downloads.FetchAsync(file, Path.Combine(gameFolder, path), path, packId, stop.Token);

                    lock (reporting)
                        progress?.Report(new InstallProgress(++finished, wanted.Count));
                }
                catch (OperationCanceledException) when (stop.IsCancellationRequested)
                {
                    // Another file failed first.
                }
                catch (DownloadFailedException e)
                {
                    Stop(new InstallFailedException(e.Message, path, e));
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    Stop(CannotWrite(path, e));
                }
            }

            void Stop(InstallFailedException reason)
            {
                Interlocked.CompareExchange(ref failure, reason, null);
                stop.Cancel();
            }
        }

        /// <summary>Returns the hash of what was written.</summary>
        private string Copy(string source, string target, string path)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            using var input = Reading(path, () => new FileStream(source, FileMode.Open, FileAccess.Read, FileShare.Read));
            using var output = Writing(path, () => createFile(target));
            var buffer = new byte[81920];

            while (Reading(path, () => input.Read(buffer)) is > 0 and var count)
            {
                hash.AppendData(buffer, 0, count);
                Writing(path, () =>
                {
                    output.Write(buffer, 0, count);
                    return count;
                });
            }

            return Convert.ToHexStringLower(hash.GetHashAndReset());
        }

        private static T Reading<T>(string path, Func<T> read)
        {
            try
            {
                return read();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                throw new InstallFailedException(
                    "One of the blueprint's files can't be read. Check that it still exists and isn't open in "
                        + $"another program, and try again. Reason: {e.Message}",
                    $"{BlueprintReader.FilesFolderName}/{path}",
                    e);
            }
        }

        private static T Writing<T>(string path, Func<T> write)
        {
            try
            {
                return write();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                throw CannotWrite(path, e);
            }
        }

        private static InstallFailedException CannotWrite(string path, Exception reason) =>
            new($"{WriteAdvice} Reason: {reason.Message}", path, reason);

        private static string WriteAdvice =>
            "Its files can't be saved. Check that the disk isn't full and that lunch may use its own folder, "
                + "and try again.";

        // Without a buffer, so that a full disk is noticed when writing and not when closing.
        private static Stream CreateFile(string path) =>
            new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 0);

        private void Save<T>(T value, string path)
        {
            using var stream = createFile(path);
            stream.Write(JsonSerializer.SerializeToUtf8Bytes(value, JsonOptions));

            if (stream is FileStream file)
                file.Flush(flushToDisk: true);
        }

        /// <summary>
        /// Windows refuses to move a folder while a virus scanner is still looking at the new
        /// files in it, so this doesn't give up right away.
        /// </summary>
        private static void MoveIntoPlace(string unfinished, string folder)
        {
            for (var attempt = 1; ; attempt++)
            {
                RejectExisting(folder);

                try
                {
                    Directory.Move(unfinished, folder);
                    return;
                }
                catch (Exception e) when (attempt < 20 && e is (IOException or UnauthorizedAccessException))
                {
                    Thread.Sleep(100);
                }
            }
        }

        private void CleanUp()
        {
            downloads.CleanUp();

            try
            {
                var names = Directory.EnumerateFileSystemEntries(unfinishedFolder)
                    .Select(entry => Path.GetFileNameWithoutExtension(entry))
                    .ToHashSet();

                foreach (var name in names)
                    CleanUp(Path.Combine(unfinishedFolder, name));
            }
            catch (DirectoryNotFoundException)
            {
                // Nothing was ever installed.
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                WarnAboutLeftovers(unfinishedFolder, e);
            }
        }

        private void CleanUp(string unfinished)
        {
            FileStream inUse;

            try
            {
                inUse = Lock(unfinished);
            }
            catch (IOException)
            {
                // Another lunch window is installing this right now.
                return;
            }

            using (inUse)
            {
                if (!Directory.Exists(unfinished))
                    return;

                KeepDownloads(unfinished);

                if (TryDelete(unfinished) is { } failure)
                    WarnAboutLeftovers(unfinished, failure);
                else
                    eventLog.Info("An install or update that wasn't finished last time was cleaned up.");
            }
        }

        private static void DeleteWantedList(string folder)
        {
            try
            {
                File.Delete(Path.Combine(folder, WantedFileName));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // The pack is complete, and nothing reads the list there.
            }
        }

        /// <summary>
        /// Saves the finished downloads of an install that failed or was cut off, so that the next
        /// try doesn't fetch them again.
        /// </summary>
        private void KeepDownloads(string unfinished)
        {
            try
            {
                var wanted = JsonSerializer.Deserialize<List<PackFile>>(
                    File.ReadAllBytes(Path.Combine(unfinished, WantedFileName)), JsonOptions);

                foreach (var file in wanted ?? [])
                {
                    var path = Path.Combine(unfinished, Pack.GameFolderName, file.Path);
                    if (File.Exists(path))
                        downloads.Keep(path, file.Sha1);
                }
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                // There were no downloads, or they have to be fetched again.
            }
        }

        private void WarnAboutLeftovers(string path, Exception reason) =>
            eventLog.Warning(
                "What is left of an install or update couldn't be cleaned up. It only takes up space, and lunch tries "
                    + $"again at the next start. Reason: {reason.Message}",
                file: path);

        private static FileStream Lock(string unfinished) =>
            new(
                unfinished + LockExtension,
                FileMode.OpenOrCreate,
                FileAccess.ReadWrite,
                FileShare.None,
                bufferSize: 1,
                FileOptions.DeleteOnClose);

        private static Exception? TryDelete(string folder)
        {
            try
            {
                Directory.Delete(folder, recursive: true);
                return null;
            }
            catch (DirectoryNotFoundException)
            {
                return null;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return e;
            }
        }
    }
}
