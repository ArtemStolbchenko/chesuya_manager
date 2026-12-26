using lunch.Models.Blueprints;
using lunch.Models.Events;
using lunch.Models.Internet;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace lunch.Models.Downloading
{
    /// <summary>
    /// Gets one exact file, from wherever it can be found. Tries its places in order, and only
    /// accepts a file with the right hash.
    /// </summary>
    internal sealed class Downloads
    {
        private readonly IReadOnlyList<IPlaceHandler> handlers;
        private readonly EventLog eventLog;
        private readonly Func<string, Stream> createFile;

        /// <param name="createFile">Replaces how files are created, to test a full disk.</param>
        public Downloads(
            IEnumerable<IPlaceHandler> handlers, EventLog eventLog, Func<string, Stream>? createFile = null)
        {
            this.handlers = handlers.ToList();
            this.eventLog = eventLog;
            this.createFile = createFile ?? CreateFile;
        }

        /// <summary>
        /// Saves the file as <paramref name="target"/>, which must not exist yet. Works in the
        /// background. If a place was skipped or failed before another one worked, this reports a
        /// warning by itself.
        /// </summary>
        /// <param name="target">
        /// Has to be in an unfinished folder, because closing lunch halfway leaves an unchecked file
        /// here. After any exception there is none.
        /// </param>
        /// <param name="name">What to call the file in messages, such as "mods/my-mod.jar".</param>
        /// <param name="pack">The id of the pack it is for.</param>
        /// <exception cref="DownloadFailedException">No place had the right file.</exception>
        /// <exception cref="IOException">The file can't be saved.</exception>
        /// <exception cref="UnauthorizedAccessException">The file can't be saved.</exception>
        public Task FetchAsync(LockedFile file, string target, string name, string? pack = null) =>
            Task.Run(async () =>
            {
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                var output = createFile(target);

                try
                {
                    await using (output)
                        await FetchAsync(file, output, name, pack);
                }
                catch
                {
                    TryDelete(target);
                    throw;
                }
            });

        private async Task FetchAsync(LockedFile file, Stream output, string name, string? pack)
        {
            var failures = new List<string>();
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
                    (failure, var offline) = await TryAsync(handler, place, file.Sha1, output);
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

            throw new DownloadFailedException(
                (noInternet
                    ? $"{name} can't be downloaded, because there is no internet. Connect and try again."
                    : $"{name} can't be downloaded from any of its places. Try again later, or ask the "
                        + "blueprint's author for help.")
                + $" What was tried:\n{string.Join('\n', failures)}");
        }

        /// <summary>Returns why this place failed, or null if the output now has the right file.</summary>
        private static async Task<(string? Failure, bool NoInternet)> TryAsync(
            IPlaceHandler handler, Place place, string sha1, Stream output)
        {
            // Removes what an earlier place left behind.
            output.SetLength(0);

            var opened = false;
            var saving = false;

            try
            {
                using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
                await using var input = await handler.OpenAsync(place);
                opened = true;
                var buffer = new byte[81920];

                while (await input.ReadAsync(buffer) is > 0 and var count)
                {
                    hash.AppendData(buffer, 0, count);
                    saving = true;
                    output.Write(buffer, 0, count);
                    saving = false;
                }

                return Convert.ToHexStringLower(hash.GetHashAndReset()) == sha1
                    ? (null, false)
                    : ("It gave a different file than the one this blueprint was made with.", false);
            }
            catch (Exception e) when (!saving)
            {
                // Whatever goes wrong in a handler only means that its place failed. Trouble with
                // the disk isn't caught, because every other place would have it too.
                return (opened ? $"The download was cut off. {e.Message}" : e.Message, e is NoInternetException);
            }
        }

        // Without a buffer, so that a full disk is noticed when writing and not when closing.
        private static Stream CreateFile(string path) =>
            new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None, bufferSize: 0);

        private static void TryDelete(string path)
        {
            try
            {
                File.Delete(path);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // It is in an unfinished folder, which is removed as a whole.
            }
        }
    }
}
