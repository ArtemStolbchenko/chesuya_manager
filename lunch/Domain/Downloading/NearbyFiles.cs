using lunch.Models.Events;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Downloading
{
    /// <summary>
    /// Finds files that are already on this PC by their hash, and only ever reads them. Remembers
    /// the hash of each file for as long as its size and time stay the same.
    /// </summary>
    internal sealed class NearbyFiles
    {
        private const int HashAtOnce = 4;
        private const int TroublesShown = 5;

        // In these, every file can be one that a pack needs. Elsewhere in a game folder only
        // archives are, and the rest is the player's.
        private static readonly HashSet<string> GameFileFolders = new(StringComparer.OrdinalIgnoreCase)
        {
            "mods", "resourcepacks", "shaderpacks", "versions", "libraries", "assets", "runtime",
        };

        private static readonly HashSet<string> SkippedFolders = new(StringComparer.OrdinalIgnoreCase)
        {
            "saves", "backups", "logs", "crash-reports", "screenshots", ".git",
        };

        private static readonly StringComparer PathComparer =
            OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

        private readonly NearbyFolders folders;
        private readonly string hashesPath;
        private readonly EventLog eventLog;
        private readonly Func<string, Stream> openFile;
        private readonly object gate = new();

        // Guarded by gate.
        private int users;
        private CancellationTokenSource stop = new();
        private Task<Found>? search;
        private Task lastSearch = Task.CompletedTask;

        // Only used by the search, and there is never more than one.
        private readonly HashSet<string> reportedTroubles = [];
        private ConcurrentDictionary<string, KnownFile>? known;

        /// <param name="hashesPath">The file that keeps the hashes between starts.</param>
        /// <param name="openFile">Replaces how files are opened for reading, to test what is read.</param>
        public NearbyFiles(
            NearbyFolders folders, string hashesPath, EventLog eventLog, Func<string, Stream>? openFile = null)
        {
            this.folders = folders;
            this.hashesPath = hashesPath;
            this.eventLog = eventLog;
            this.openFile = openFile ?? OpenFile;
        }

        /// <summary>
        /// Call this before <see cref="FindAsync"/>, and dispose the result when done. The folders
        /// are searched once for everyone whose use overlaps, so that asking for thousands of files
        /// together is cheap. The next use after that notices what has changed.
        /// </summary>
        public IDisposable Use()
        {
            lock (gate)
                users++;

            return new Usage(this);
        }

        /// <summary>
        /// The full paths of files that should have this hash. Check them when reading, because a
        /// file can have changed or be damaged.
        /// </summary>
        public async Task<IReadOnlyList<string>> FindAsync(string sha1, CancellationToken cancellation)
        {
            Task<Found> current;

            lock (gate)
            {
                if (users == 0)
                    throw new InvalidOperationException($"Call {nameof(Use)} first.");

                current = search ??= StartSearch(lastSearch, stop.Token);
            }

            var found = await current.WaitAsync(cancellation).ConfigureAwait(false);
            return [.. found.ByHash[sha1], .. found.InAssets(sha1)];
        }

        /// <exception cref="IOException">It can't be opened.</exception>
        /// <exception cref="UnauthorizedAccessException">It can't be opened.</exception>
        public Stream Open(string path) => openFile(path);

        private void EndUse()
        {
            lock (gate)
            {
                if (--users > 0)
                    return;

                // Nobody waits for it anymore.
                stop.Cancel();
                stop = new CancellationTokenSource();
                lastSearch = search ?? lastSearch;
                search = null;
            }
        }

        private Task<Found> StartSearch(Task previous, CancellationToken cancellation) =>
            Task.Run(
                async () =>
                {
                    await previous.ConfigureAwait(ConfigureAwaitOptions.SuppressThrowing);
                    return await SearchAsync(cancellation);
                },
                CancellationToken.None);

        private async Task<Found> SearchAsync(CancellationToken cancellation)
        {
            var troubles = new ConcurrentQueue<string>();
            var listed = new List<string>();
            var files = new Dictionary<string, FileInfo>(PathComparer);
            var assets = new HashSet<string>(PathComparer);
            var seen = new HashSet<(string, bool)>();

            foreach (var folder in await folders.ListAsync(listed))
                List(folder, files, assets, seen, troubles, cancellation);

            known ??= ReadKnown();
            var changed = 0;

            try
            {
                await Parallel.ForEachAsync(
                    files.Values,
                    new ParallelOptions { MaxDegreeOfParallelism = HashAtOnce, CancellationToken = cancellation },
                    async (file, token) =>
                    {
                        if (await HashAsync(file, troubles, token))
                            Interlocked.Increment(ref changed);
                    });

                // Files on a drive that isn't connected now may come back unchanged.
                foreach (var path in known.Keys.Where(path => !files.ContainsKey(path)))
                {
                    if (!File.Exists(path) && Directory.Exists(Path.GetPathRoot(path)) && known.TryRemove(path, out _))
                        changed++;
                }
            }
            finally
            {
                if (changed > 0)
                    SaveKnown();
            }

            Report([.. listed, .. troubles]);

            return new Found(
                files.Keys.Where(known.ContainsKey).ToLookup(path => known[path].Sha1),
                [.. assets]);
        }

        /// <summary>
        /// Follows links to files and folders, and gives everything under its real path. That way
        /// nothing is looked at twice, and links that go around in a circle end.
        /// </summary>
        private static void List(
            NearbyFolder start,
            Dictionary<string, FileInfo> files,
            HashSet<string> assets,
            HashSet<(string, bool)> seen,
            ConcurrentQueue<string> troubles,
            CancellationToken cancellation)
        {
            var waiting = new Stack<(DirectoryInfo Folder, bool HasOnlyGameFiles)>();
            waiting.Push((new DirectoryInfo(start.Path), start.HasOnlyGameFiles));

            while (waiting.TryPop(out var next))
            {
                cancellation.ThrowIfCancellationRequested();
                var (folder, hasOnlyGameFiles) = next;

                try
                {
                    folder = (DirectoryInfo)FollowLink(folder);
                    var path = Path.TrimEndingDirectorySeparator(folder.FullName);

                    if (!seen.Add((OperatingSystem.IsWindows() ? path.ToUpperInvariant() : path, hasOnlyGameFiles)))
                        continue;

                    foreach (var item in folder.GetFileSystemInfos())
                    {
                        if (item is DirectoryInfo inner)
                        {
                            // Minecraft names these thousands of files after their hash, so they
                            // can be found without listing or hashing them.
                            if (IsNamed(inner, "objects") && IsNamed(folder, "assets"))
                                assets.Add(FollowLink(inner).FullName);
                            else if (!SkippedFolders.Contains(inner.Name))
                                waiting.Push((inner, hasOnlyGameFiles || GameFileFolders.Contains(inner.Name)));
                        }
                        else if (hasOnlyGameFiles || item.Extension.ToLowerInvariant() is ".jar" or ".zip")
                        {
                            AddFile((FileInfo)item);
                        }
                    }
                }
                catch (DirectoryNotFoundException)
                {
                    // Not on this PC, or a link to something that is gone.
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    troubles.Enqueue($"{folder.FullName}: {e.Message}");
                }
            }

            void AddFile(FileInfo file)
            {
                try
                {
                    if (FollowLink(file) is FileInfo { Exists: true } real)
                        files[real.FullName] = real;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    troubles.Enqueue($"{file.FullName}: {e.Message}");
                }
            }
        }

        private static bool IsNamed(DirectoryInfo folder, string name) =>
            folder.Name.Equals(name, StringComparison.OrdinalIgnoreCase);

        private static FileSystemInfo FollowLink(FileSystemInfo item) =>
            item.Exists && item.Attributes.HasFlag(FileAttributes.ReparsePoint)
                ? item.ResolveLinkTarget(returnFinalTarget: true) ?? item
                : item;

        /// <summary>Returns whether what is known about the file has changed.</summary>
        private async Task<bool> HashAsync(
            FileInfo file, ConcurrentQueue<string> troubles, CancellationToken cancellation)
        {
            var path = file.FullName;

            try
            {
                var (length, modified) = (file.Length, file.LastWriteTimeUtc);

                if (known!.TryGetValue(path, out var before)
                    && before.Length == length
                    && before.Modified == modified)
                {
                    return false;
                }

                await using var stream = openFile(path);
                var sha1 = Convert.ToHexStringLower(await SHA1.HashDataAsync(stream, cancellation));
                known[path] = new KnownFile(length, modified, sha1);
                return true;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                if (e is not (FileNotFoundException or DirectoryNotFoundException))
                    troubles.Enqueue($"{path}: {e.Message}");

                return known!.TryRemove(path, out _);
            }
        }

        private ConcurrentDictionary<string, KnownFile> ReadKnown()
        {
            try
            {
                var saved = JsonSerializer.Deserialize<Dictionary<string, KnownFile?>>(File.ReadAllBytes(hashesPath));
                return new(
                    from entry in saved ?? []
                    where entry.Value?.Sha1 is not null
                    select KeyValuePair.Create(entry.Key, entry.Value));
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                // The first search, or everything is hashed once more.
                return [];
            }
        }

        private void SaveKnown()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(hashesPath)!);
                var unfinished = hashesPath + ".tmp";
                File.WriteAllBytes(unfinished, JsonSerializer.SerializeToUtf8Bytes(known));
                File.Move(unfinished, hashesPath, overwrite: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // It only saves time, so the next start hashes these files again.
            }
        }

        /// <summary>Every trouble is only reported once, and not again at each install.</summary>
        private void Report(IEnumerable<string> troubles)
        {
            var added = troubles.Where(reportedTroubles.Add).ToList();

            if (added.Count == 0)
                return;

            var more = added.Count > TroublesShown ? $"\n- and {added.Count - TroublesShown} more" : "";
            eventLog.Warning(
                "Some files on this PC couldn't be read, so lunch may download things that are already here. "
                    + "Close other launchers and try again if that matters. What couldn't be read:\n"
                    + string.Join('\n', added.Take(TroublesShown).Select(trouble => $"- {trouble}"))
                    + more);
        }

        // Doesn't get in the way of other launchers and games that use the file.
        private static Stream OpenFile(string path) =>
            new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

        private sealed record KnownFile(long Length, DateTime Modified, string Sha1);

        private sealed record Found(ILookup<string, string> ByHash, IReadOnlyList<string> AssetFolders)
        {
            public IEnumerable<string> InAssets(string sha1) =>
                AssetFolders.Select(folder => Path.Combine(folder, sha1[..2], sha1)).Where(File.Exists);
        }

        private sealed class Usage(NearbyFiles files) : IDisposable
        {
            private int disposed;

            public void Dispose()
            {
                if (Interlocked.Exchange(ref disposed, 1) == 0)
                    files.EndUse();
            }
        }
    }
}
