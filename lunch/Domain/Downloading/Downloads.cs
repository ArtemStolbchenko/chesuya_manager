using lunch.Models.Blueprints;
using lunch.Models.Events;
using lunch.Models.Internet;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Downloading
{
    /// <summary>
    /// Gets one exact file, from wherever it can be found. Looks on this PC first, then tries the
    /// file's places in order, and only accepts a file with the right hash. What it has of a file
    /// is kept when it fails, so that the next try goes on from there.
    /// </summary>
    internal sealed class Downloads
    {
        // A place has to give this much within the time limit, so that one that only drips
        // can't keep an install waiting forever.
        private const int MinProgress = 16 * 1024;

        private static readonly TimeSpan KeepFor = TimeSpan.FromDays(30);

        private readonly IReadOnlyList<IPlaceHandler> handlers;
        private readonly EventLog eventLog;
        private readonly string keptFolder;
        private readonly DownloadLimits limits;
        private readonly Func<string, Stream> openFile;
        private readonly NearbyFiles? nearby;
        private readonly SemaphoreSlim slots;

        // The hashes whose file in the kept folder is being used right now.
        private readonly ConcurrentDictionary<string, bool> inUse = [];

        /// <param name="keptFolder">
        /// Holds unfinished downloads and the ones a failed install didn't use, each named after
        /// the hash it should get. Has to be on the same disk as the targets.
        /// </param>
        /// <param name="openFile">Replaces how files are opened for writing, to test a full disk.</param>
        /// <param name="nearby">Finds files that are already on this PC. Null means not to look there.</param>
        public Downloads(
            IEnumerable<IPlaceHandler> handlers,
            EventLog eventLog,
            string keptFolder,
            DownloadLimits? limits = null,
            Func<string, Stream>? openFile = null,
            NearbyFiles? nearby = null)
        {
            this.handlers = handlers.ToList();
            this.eventLog = eventLog;
            this.keptFolder = keptFolder;
            this.limits = limits ?? DownloadLimits.Default;
            this.openFile = openFile ?? OpenFile;
            this.nearby = nearby;
            slots = new SemaphoreSlim(this.limits.AtOnce);
        }

        /// <summary>
        /// Saves the file as <paramref name="target"/>, which must not exist yet. It only appears
        /// there once it is complete and checked. Works in the background. Can be called for many
        /// files at once, and then fetches a few at a time. If a place was skipped or failed before
        /// another one worked, this reports a warning by itself.
        /// </summary>
        /// <param name="name">What to call the file in messages, such as "mods/my-mod.jar".</param>
        /// <param name="pack">The id of the pack it is for.</param>
        /// <exception cref="DownloadFailedException">No place had the right file.</exception>
        /// <exception cref="IOException">The file can't be saved.</exception>
        /// <exception cref="UnauthorizedAccessException">The file can't be saved.</exception>
        /// <exception cref="OperationCanceledException">It was cancelled.</exception>
        public async Task FetchAsync(
            LockedFile file,
            string target,
            string name,
            string? pack = null,
            CancellationToken cancellation = default)
        {
            // Starts before waiting for a turn, so that files asked for together share one search.
            using var search = nearby?.Use();

            await Task.Run(
                async () =>
                {
                    await slots.WaitAsync(cancellation);

                    try
                    {
                        await FetchToAsync(file, target, name, pack, cancellation);
                    }
                    finally
                    {
                        slots.Release();
                    }
                },
                cancellation).ConfigureAwait(false);
        }

        /// <summary>
        /// Takes back a fetched file that isn't needed after all, so that it doesn't have to be
        /// downloaded again. If that doesn't work, the file stays where it is.
        /// </summary>
        public void Keep(string path, string sha1)
        {
            // Virus scanners on Windows keep new files busy for a moment.
            for (var attempt = 1; File.Exists(path); attempt++)
            {
                try
                {
                    Directory.CreateDirectory(keptFolder);
                    File.Move(path, KeptPath(sha1), overwrite: true);
                    return;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    // It only saves time, so the next try can also download it again.
                    if (attempt == 10)
                        return;

                    Thread.Sleep(100);
                }
            }
        }

        /// <summary>Removes kept files that nobody came back for.</summary>
        public void CleanUp()
        {
            try
            {
                foreach (var file in new DirectoryInfo(keptFolder).EnumerateFiles())
                {
                    if (file.LastWriteTimeUtc < DateTime.UtcNow - KeepFor)
                        TryDelete(file.FullName);
                }
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // Nothing was kept, or it only takes up space until the next start.
            }
        }

        private async Task FetchToAsync(
            LockedFile file, string target, string name, string? pack, CancellationToken cancellation)
        {
            RejectExisting(target);
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            Directory.CreateDirectory(keptFolder);

            var isMine = inUse.TryAdd(file.Sha1, true);
            string? path = null;

            try
            {
                (var output, path) = Open(file.Sha1, isMine);

                await using (output)
                {
                    using var partial = new PartialFile(output);
                    await FetchAsync(file, partial, name, pack, cancellation);
                }

                await MoveIntoPlaceAsync(path, target);
            }
            catch
            {
                if (path is not null && (path != KeptPath(file.Sha1) || IsEmpty(path)))
                    TryDelete(path);

                throw;
            }
            finally
            {
                if (isMine)
                    inUse.TryRemove(file.Sha1, out _);
            }
        }

        /// <summary>
        /// Opens what was kept of a file. If that is in use, here or in another lunch window, this
        /// starts a separate one.
        /// </summary>
        private (Stream Output, string Path) Open(string sha1, bool isMine)
        {
            if (isMine)
            {
                try
                {
                    return (openFile(KeptPath(sha1)), KeptPath(sha1));
                }
                catch (IOException)
                {
                    // If this wasn't because it is in use, the separate one fails too.
                }
            }

            var separate = $"{KeptPath(sha1)}-{Guid.NewGuid():N}";
            return (openFile(separate), separate);
        }

        private async Task FetchAsync(
            LockedFile file, PartialFile partial, string name, string? pack, CancellationToken cancellation)
        {
            // Kept from an earlier try.
            if (partial.Length > 0 && partial.Sha1 == file.Sha1)
                return;

            var failures = new List<string>();

            if (await CopyNearbyAsync(file.Sha1, partial, failures, cancellation))
                return;

            var noInternet = false;

            foreach (var place in file.From)
            {
                var handler = handlers.FirstOrDefault(h => h.Handles(place));
                string? failure;

                if (handler is null)
                {
                    failure = "Skipped, because this version of lunch doesn't know this kind of place. "
                        + "A newer one may.";
                }
                else if (noInternet && handler.NeedsInternet)
                {
                    failure = "Not tried, because there is no internet.";
                }
                else
                {
                    (failure, var offline) = await TryAsync(handler, place, file.Sha1, partial, cancellation);
                    noInternet |= offline;
                }

                if (failure is null)
                {
                    if (failures.Count > 0)
                    {
                        eventLog.Warning(
                            $"{name} was downloaded from {place.Description}, because this didn't work:\n"
                                + string.Join('\n', failures),
                            pack,
                            name);
                    }

                    return;
                }

                failures.Add($"- {place.Description}: {failure}");
            }

            if (file.From.Count == 0)
            {
                throw new DownloadFailedException(string.Join('\n', failures.Prepend(
                    $"{name} came with the blueprint and can't be downloaded, and there is no good copy of it on this "
                        + "PC. If the blueprint has changed, update the pack instead.")));
            }

            throw new DownloadFailedException(
                (noInternet
                    ? $"{name} can't be downloaded, because there is no internet. Connect and try again."
                    : $"{name} can't be downloaded from any of its places. Try again later, or ask the "
                        + "blueprint's author for help.")
                + $" What was tried:\n{string.Join('\n', failures)}");
        }

        /// <summary>Returns whether the file is now complete, from a copy that is already on this PC.</summary>
        private async Task<bool> CopyNearbyAsync(
            string sha1, PartialFile partial, List<string> failures, CancellationToken cancellation)
        {
            if (nearby is null)
                return false;

            foreach (var path in await nearby.FindAsync(sha1, cancellation))
            {
                var saving = false;

                try
                {
                    await using var input = nearby.Open(path);
                    var buffer = new byte[81920];
                    saving = true;
                    partial.StartOver();
                    saving = false;

                    while (await input.ReadAsync(buffer, cancellation) is > 0 and var count)
                    {
                        saving = true;
                        partial.Append(buffer.AsSpan(0, count));
                        saving = false;
                    }

                    if (partial.Sha1 == sha1)
                        return true;

                    failures.Add($"- {path}: This copy is damaged or was just changed.");
                }
                catch (Exception e) when (!saving && e is (FileNotFoundException or DirectoryNotFoundException))
                {
                    // It was removed since the search.
                    continue;
                }
                catch (Exception e) when (!saving && e is (IOException or UnauthorizedAccessException))
                {
                    failures.Add($"- {path}: {e.Message}");
                }

                partial.StartOver();
            }

            return false;
        }

        /// <summary>
        /// Returns why this place failed, or null if the file is now complete. Short failures are
        /// tried again, for as long as the file keeps growing.
        /// </summary>
        private async Task<(string? Failure, bool NoInternet)> TryAsync(
            IPlaceHandler handler, Place place, string sha1, PartialFile partial, CancellationToken cancellation)
        {
            var failed = 0;
            var furthest = partial.Length;
            var startedOver = false;

            while (true)
            {
                var attempt = await AttemptAsync(handler, place, partial, cancellation);

                if (attempt.Failure is null)
                {
                    if (partial.Sha1 == sha1)
                        return (null, false);

                    partial.StartOver();

                    // The first part may have been damaged, or come from a place with another file.
                    if (attempt.Continued && !startedOver)
                    {
                        startedOver = true;
                        continue;
                    }

                    return ("It gave a different file than the one this blueprint was made with.", false);
                }

                if (partial.Length >= furthest + MinProgress)
                {
                    furthest = partial.Length;
                    failed = 0;
                }

                if (!attempt.MayPass || failed == limits.Pauses.Count)
                    return (attempt.Failure, attempt.NoInternet);

                await Task.Delay(limits.Pauses[failed++], cancellation);
            }
        }

        /// <summary>Adds what the place gives to the file, without checking the result.</summary>
        private async Task<Attempt> AttemptAsync(
            IPlaceHandler handler, Place place, PartialFile partial, CancellationToken cancellation)
        {
            using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            limit.CancelAfter(limits.Silence);
            var opened = false;
            var saving = false;

            try
            {
                // Waiting with the limit as well, in case a handler ignores it.
                var (content, continues) = await handler.OpenAsync(place, partial.Length, limit.Token)
                    .WaitAsync(limit.Token);
                await using var input = content;
                opened = true;
                continues &= partial.Length > 0;

                if (!continues)
                {
                    saving = true;
                    partial.StartOver();
                    saving = false;
                }

                var buffer = new byte[81920];
                var progress = 0;

                while (await input.ReadAsync(buffer, limit.Token).AsTask().WaitAsync(limit.Token)
                    is > 0 and var count)
                {
                    saving = true;
                    partial.Append(buffer.AsSpan(0, count));
                    saving = false;
                    progress += count;

                    if (progress >= MinProgress)
                    {
                        progress = 0;
                        limit.CancelAfter(limits.Silence);
                    }
                }

                return new Attempt(null, continues);
            }
            catch (Exception e) when (!saving && !cancellation.IsCancellationRequested)
            {
                // Whatever goes wrong in a handler only means that its place failed. Trouble with
                // the disk isn't caught, because every other place would have it too.
                if (limit.IsCancellationRequested)
                {
                    return new Attempt(
                        opened
                            ? "The download was cut off. The server stopped sending, or was much too slow."
                            : "The server didn't answer in time.",
                        MayPass: true);
                }

                return opened
                    ? new Attempt($"The download was cut off. {e.Message}", MayPass: true)
                    : new Attempt(
                        e.Message,
                        MayPass: e is NetworkException { MayPass: true },
                        NoInternet: e is NoInternetException);
            }
        }

        private string KeptPath(string sha1) => Path.Combine(keptFolder, sha1);

        // Without a buffer, so that a full disk is noticed when writing and not when closing.
        private static Stream OpenFile(string path) =>
            new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, bufferSize: 0);

        private static void RejectExisting(string target)
        {
            if (Path.Exists(target))
                throw new IOException($"\"{target}\" already exists.");
        }

        /// <summary>
        /// Windows can refuse to move a file while a virus scanner is still looking at it, so this
        /// doesn't give up right away.
        /// </summary>
        private static async Task MoveIntoPlaceAsync(string path, string target)
        {
            for (var attempt = 1; ; attempt++)
            {
                RejectExisting(target);

                try
                {
                    File.Move(path, target);
                    return;
                }
                catch (Exception e) when (attempt < 20 && e is (IOException or UnauthorizedAccessException))
                {
                    await Task.Delay(100);
                }
            }
        }

        private static bool IsEmpty(string path) => new FileInfo(path) is { Exists: true, Length: 0 };

        private static void TryDelete(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // It only takes up space until CleanUp removes it.
            }
        }

        /// <param name="Continued">Whether it went on after what was already there.</param>
        private sealed record Attempt(
            string? Failure, bool Continued = false, bool MayPass = false, bool NoInternet = false);
    }
}
