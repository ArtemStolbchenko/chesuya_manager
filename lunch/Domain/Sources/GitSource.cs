using lunch.Models.Events;
using lunch.Models.Internet;
using lunch.Persistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace lunch.Models.Sources
{
    /// <summary>
    /// The blueprints in a git repo, such as one on GitHub. Keeps a copy on this PC, so the last
    /// known blueprints work without internet.
    /// </summary>
    /// <remarks>
    /// The files of each version of the repo get a new folder and are never changed after that.
    /// An install can go on reading its blueprint while a newer version arrives.
    /// </remarks>
    internal sealed class GitSource : IBlueprintSource
    {
        public const string UsualAddress = "https://github.com/ArtemStolbchenko/chesuya";

        private const string CopyFolderName = "git";
        private const string LatestFileName = "latest.json";

        private readonly string sourcesFolder;
        private readonly Settings settings;
        private readonly Network network;
        private readonly EventLog eventLog;
        private readonly Func<DateTimeOffset> now;
        private readonly object gate = new();

        // Guarded by gate.
        private Task<SourceListing>? listing;

        // Only used by the listing that is running.
        private bool isCleanedUp;

        /// <param name="sourcesFolder">Gets one folder for each repo.</param>
        /// <param name="now">Replaces the clock in tests.</param>
        public GitSource(
            string sourcesFolder, Settings settings, Network network, EventLog eventLog, Func<DateTimeOffset>? now = null)
        {
            this.sourcesFolder = sourcesFolder;
            this.settings = settings;
            this.network = network;
            this.eventLog = eventLog;
            this.now = now ?? (() => DateTimeOffset.UtcNow);
        }

        public bool NeedsInternet => true;

        public static string AddressIn(SettingsValues values) =>
            string.IsNullOrWhiteSpace(values.BlueprintRepo) ? UsualAddress : values.BlueprintRepo;

        public async Task<SourceListing?> ListKnownAsync()
        {
            var address = AddressIn(await settings.ReadAsync().ConfigureAwait(false));

            return await Task.Run(() =>
            {
                var folder = FolderOf(address);

                // A damaged file is reported by the check that comes after this.
                return ReadLatest(folder, out _) is { } latest && HasFiles(folder, latest)
                    ? new SourceListing(Read(folder, latest))
                    : null;
            }).ConfigureAwait(false);
        }

        /// <summary>
        /// Looks for changes first. If that fails, the last known blueprints are listed with a
        /// note.
        /// </summary>
        public Task<SourceListing> ListAsync()
        {
            lock (gate)
            {
                // Pressing "Look again" twice doesn't need two checks.
                if (listing is null || listing.IsCompleted)
                    listing = Task.Run(CheckAndListAsync);

                return listing;
            }
        }

        private async Task<SourceListing> CheckAndListAsync()
        {
            var address = AddressIn(await settings.ReadAsync());
            var folder = FolderOf(address);

            try
            {
                Directory.CreateDirectory(folder);
                using var inUse = Lock(folder);
                return await CheckAndListAsync(address, folder);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                return ListLatest(address, folder, ReadLatest(folder, out _), e.Message, isOffline: false);
            }
        }

        private async Task<SourceListing> CheckAndListAsync(string address, string folder)
        {
            var copy = new GitCopy(Path.Combine(folder, CopyFolderName));
            var known = ReadLatest(folder, out var isDamaged);

            if (isDamaged)
                ReportDamage(address);

            CleanUp(folder, known);

            try
            {
                var latest = await GetLatestAsync(address, folder, copy, known);
                return new SourceListing(Read(folder, latest));
            }
            catch (NetworkException e)
            {
                known = TryRepair(address, folder, copy, known);
                return ListLatest(address, folder, known, e.Message, e is NoInternetException);
            }
        }

        private async Task<Latest> GetLatestAsync(string address, string folder, GitCopy copy, Latest? known)
        {
            try
            {
                // The copy was there before, so someone or something removed it.
                if (known?.Commit is not null && copy.Latest() is null)
                    throw new GitCopyDamagedException();

                return await FetchAsync(address, folder, copy, known);
            }
            catch (GitCopyDamagedException)
            {
                ReportDamage(address);
                copy.Delete();
                return await FetchAsync(address, folder, copy, known);
            }
        }

        private async Task<Latest> FetchAsync(string address, string folder, GitCopy copy, Latest? known)
        {
            await network.FetchAsync(copy, address);
            var latest = WriteFiles(address, folder, copy, known) with { CheckedAt = now() };
            Save(folder, latest);

            if (latest.Commit is not null && latest.Commit != known?.Commit)
                eventLog.Info($"The newest blueprints were fetched from {address}.");

            return latest;
        }

        /// <summary>Makes sure that the files of the last fetch are there and unchanged.</summary>
        private Latest WriteFiles(string address, string folder, GitCopy copy, Latest? known)
        {
            var commit = copy.Latest();

            if (commit is null)
                return new Latest(null, null, default);

            if (known?.Commit == commit)
            {
                if (HasFiles(folder, known)
                    && copy.IsUnchanged(commit, FilesOf(folder, known.Files!), IndexOf(folder, known.Files!)))
                {
                    return known;
                }

                ReportDamage(address);
            }

            // Short, because some programs on Windows can't open long paths.
            var name = Guid.NewGuid().ToString("N")[..8];
            copy.CheckOut(commit, FilesOf(folder, name), IndexOf(folder, name));
            return new Latest(commit, name, known?.CheckedAt ?? default);
        }

        /// <summary>
        /// Damaged files can be written again without internet, as long as the git copy is fine.
        /// </summary>
        private Latest? TryRepair(string address, string folder, GitCopy copy, Latest? known)
        {
            if (known?.Commit is null || copy.Latest() != known.Commit)
                return known;

            try
            {
                var latest = WriteFiles(address, folder, copy, known);

                if (latest != known)
                    Save(folder, latest);

                return latest;
            }
            catch (GitCopyDamagedException)
            {
                return null;
            }
        }

        private SourceListing ListLatest(
            string address, string folder, Latest? latest, string reason, bool isOffline)
        {
            if (latest is null || (latest.Commit is not null && !HasFiles(folder, latest)))
            {
                throw new SourceUnavailableException(
                    $"The blueprints can't be fetched from {address}. {reason} Look again later, or choose a "
                        + "folder that has blueprints in it.");
            }

            var note = $"lunch couldn't look for changes. {reason} "
                + $"These blueprints are from {Age(now() - latest.CheckedAt)}.";

            // Being offline is normal, so it doesn't need a warning at every start.
            if (isOffline)
                eventLog.Info(note);
            else
                eventLog.Warning(note);

            return new SourceListing(Read(folder, latest), note);
        }

        private static string Age(TimeSpan age) => age switch
        {
            { TotalHours: < 1 } => "less than an hour ago",
            { TotalHours: < 2 } => "an hour ago",
            { TotalDays: < 1 } => $"{(int)age.TotalHours} hours ago",
            { TotalDays: < 2 } => "a day ago",
            _ => $"{(int)age.TotalDays} days ago",
        };

        private void ReportDamage(string address) => eventLog.Warning(
            $"The copy of {address} on this PC was damaged or changed, so lunch replaces it with a fresh one. "
                + "Your installed packs aren't affected.");

        /// <summary>
        /// Removes the files of older versions. Only once, because an install may be reading a
        /// version that was the latest since lunch was started.
        /// </summary>
        private void CleanUp(string folder, Latest? latest)
        {
            if (isCleanedUp)
                return;

            isCleanedUp = true;

            foreach (var old in Directory.EnumerateDirectories(folder))
            {
                if (Path.GetFileName(old) is var name && (name == CopyFolderName || name == latest?.Files))
                    continue;

                try
                {
                    Directory.Delete(old, recursive: true);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    // Only takes up space, and is tried again at the next start.
                }
            }
        }

        private static FileStream Lock(string folder)
        {
            try
            {
                // Windows and Linux both release it when lunch is closed or crashes.
                return new FileStream(
                    Path.Combine(folder, ".lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            }
            catch (IOException e)
            {
                throw new IOException($"Another lunch window may be doing that right now. Reason: {e.Message}", e);
            }
        }

        private static Latest? ReadLatest(string folder, out bool isDamaged)
        {
            isDamaged = false;

            try
            {
                return JsonSerializer.Deserialize<Latest>(File.ReadAllText(Path.Combine(folder, LatestFileName)))
                    ?? throw new JsonException("The file is empty.");
            }
            catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
            {
                return null;
            }
            catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
            {
                isDamaged = true;
                return null;
            }
        }

        private static void Save(string folder, Latest latest)
        {
            // The real file is only ever replaced by a complete one.
            var path = Path.Combine(folder, LatestFileName);
            File.WriteAllText(path + ".tmp", JsonSerializer.Serialize(latest));
            File.Move(path + ".tmp", path, overwrite: true);
        }

        private static IReadOnlyList<ListedBlueprint> Read(string folder, Latest latest) =>
            latest.Files is null ? [] : FolderSource.List(FilesOf(folder, latest.Files));

        private static bool HasFiles(string folder, Latest latest) =>
            latest.Files is not null && Directory.Exists(FilesOf(folder, latest.Files));

        private static string FilesOf(string folder, string name) => Path.Combine(folder, name, "repo");

        private static string IndexOf(string folder, string name) => Path.Combine(folder, name, "index");

        /// <summary>Another address gets another folder, so that repos never mix.</summary>
        private string FolderOf(string address) => Path.Combine(
            sourcesFolder, Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(address)))[..16]);

        /// <param name="Commit">Null if the repo was empty.</param>
        /// <param name="Files">The folder with the files of that commit. Null if there are none.</param>
        /// <param name="CheckedAt">When the repo was last reached.</param>
        private sealed record Latest(string? Commit, string? Files, DateTimeOffset CheckedAt);
    }
}
