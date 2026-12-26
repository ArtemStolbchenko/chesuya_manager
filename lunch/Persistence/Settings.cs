using lunch.Models.Events;
using System;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Persistence
{
    /// <summary>
    /// Reads and saves what lunch remembers between starts. Can be used from any thread, and does
    /// its file work in the background. Trouble with the file is reported to the event log.
    /// </summary>
    internal sealed class Settings : IDisposable
    {
        private static readonly TimeSpan DisposeTimeout = TimeSpan.FromSeconds(2);
        private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

        private readonly string path;
        private readonly EventLog eventLog;
        private readonly object gate = new();

        // Guarded by gate.
        private Task fileWork = Task.CompletedTask;

        // Only used by fileWork, which runs one step at a time.
        private SettingsValues? current;
        private SettingsValues? saved;
        private bool mustKeepFile;
        private bool toldAboutFailure;

        /// <param name="path">The JSON file that keeps the settings.</param>
        public Settings(string path, EventLog eventLog)
        {
            this.path = path;
            this.eventLog = eventLog;
        }

        /// <summary>The settings as they are now.</summary>
        public Task<SettingsValues> ReadAsync() => Enqueue(Load);

        /// <summary>
        /// Changes the settings and saves them, such as
        /// <c>ChangeAsync(s => s with { Username = "Alex" })</c>. If saving fails, the change
        /// still counts until lunch is closed.
        /// </summary>
        public Task ChangeAsync(Func<SettingsValues, SettingsValues> change) => Enqueue(() =>
        {
            current = change(Load());

            if (current != saved)
                Save(current);

            return current;
        });

        /// <summary>Gives changes that are still being saved a moment to reach the disk.</summary>
        public void Dispose() => Enqueue(() => current).Wait(DisposeTimeout);

        private Task<T> Enqueue<T>(Func<T> step)
        {
            lock (gate)
            {
                var next = fileWork.ContinueWith(
                    _ => step(),
                    CancellationToken.None,
                    TaskContinuationOptions.None,
                    TaskScheduler.Default);

                fileWork = next;
                return next;
            }
        }

        private SettingsValues Load()
        {
            if (current is not null)
                return current;

            current = new SettingsValues();

            try
            {
                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
                current = JsonSerializer.Deserialize<SettingsValues>(stream, JsonOptions)
                    ?? throw new JsonException("The file has no settings in it.");
                saved = current;
            }
            catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
            {
                // Nothing was saved yet.
            }
            catch (Exception exception) when (exception is JsonException or ArgumentException)
            {
                mustKeepFile = true;
                ReportDamaged(exception);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                // The file may be fine, so it is only moved out of the way if something is saved.
                mustKeepFile = true;
                eventLog.Warning(
                    "The settings can't be opened, so lunch starts without them. Close other programs that "
                        + $"may be using this file and restart lunch. Reason: {exception.Message}",
                    file: path);
            }

            return current;
        }

        private void ReportDamaged(Exception damage)
        {
            string result;

            try
            {
                result = $"The damaged file was kept as {MoveFileAside()}.";
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                result = $"The damaged file couldn't be renamed: {exception.Message}";
            }

            eventLog.Warning(
                "The settings are damaged, so lunch starts without them. Enter your username again. "
                    + $"{result} Reason: {damage.Message}",
                file: path);
        }

        private void Save(SettingsValues values)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path)!);

                // The real file is only ever replaced by a complete one.
                var unfinished = path + ".tmp";
                using (var stream = new FileStream(unfinished, FileMode.Create, FileAccess.Write, FileShare.None))
                {
                    JsonSerializer.Serialize(stream, values, JsonOptions);
                    stream.Flush(flushToDisk: true);
                }

                if (mustKeepFile)
                    MoveFileAside();

                File.Move(unfinished, path, overwrite: true);

                saved = values;
                toldAboutFailure = false;
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                if (toldAboutFailure)
                    return;

                toldAboutFailure = true;
                eventLog.Warning(
                    "The settings can't be saved. lunch uses them until it is closed, and tries again with the "
                        + "next change. Check that the disk isn't full and that lunch may use this file. "
                        + $"Reason: {exception.Message}",
                    file: path);
            }
        }

        /// <summary>Renames the current file to an unused name, and returns that name.</summary>
        private string MoveFileAside()
        {
            var number = 1;
            string target;

            do
            {
                target = Path.ChangeExtension(path, $".old-{number++}.json");
            }
            while (File.Exists(target));

            try
            {
                File.Move(path, target);
            }
            catch (FileNotFoundException)
            {
                // Someone removed it in the meantime, so there is nothing left to keep.
            }

            mustKeepFile = false;
            return Path.GetFileName(target);
        }
    }
}
