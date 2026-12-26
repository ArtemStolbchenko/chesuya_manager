using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Events
{
    /// <summary>
    /// The history of what lunch did and what went wrong. Every part of lunch reports to it,
    /// from any thread. Reporting never throws and never waits for the disk.
    /// </summary>
    internal sealed class EventLog : IDisposable
    {
        private static readonly TimeSpan DisposeTimeout = TimeSpan.FromSeconds(2);

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            IgnoreReadOnlyProperties = true,
            RespectNullableAnnotations = true,
            RespectRequiredConstructorParameters = true,
        };

        private readonly string path;
        private readonly object gate = new();

        // Guarded by gate.
        private readonly Queue<LogEvent> unsaved = [];
        private Task fileWork = Task.CompletedTask;

        // Only used by fileWork, which runs one step at a time.
        private IReadOnlyList<LogEvent>? earlier;
        private bool startOnNewLine;
        private bool toldAboutFailure;

        /// <param name="path">The file that keeps the events, one JSON object per line.</param>
        public EventLog(string path)
        {
            this.path = path;
        }

        /// <summary>Raised for every new event, on the thread that reported it.</summary>
        public event Action<LogEvent>? Reported;

        /// <summary>Normal work, such as "Chesuya was updated, 3 mods added".</summary>
        public void Info(string message, string? pack = null, string? file = null) =>
            Report(EventLevel.Info, message, pack, file);

        /// <summary>It worked, but not as intended. The window shows this right away.</summary>
        public void Warning(string message, string? pack = null, string? file = null) =>
            Report(EventLevel.Warning, message, pack, file);

        /// <summary>
        /// Something stopped. Say why, and what to do about it. The window shows this right away.
        /// </summary>
        public void Problem(string message, string? pack = null, string? file = null) =>
            Report(EventLevel.Problem, message, pack, file);

        /// <summary>The events from before lunch was started this time, oldest first.</summary>
        public async Task<IReadOnlyList<LogEvent>> ReadEarlierAsync()
        {
            await Enqueue(LoadEarlier).ConfigureAwait(false);
            return earlier!;
        }

        /// <summary>Gives events that are still being saved a moment to reach the disk.</summary>
        public void Dispose() => Enqueue(SaveUnsaved).Wait(DisposeTimeout);

        private void Report(EventLevel level, string message, string? pack, string? file)
        {
            LogEvent logEvent;

            lock (gate)
            {
                logEvent = new LogEvent(DateTimeOffset.Now, level, message, pack, file);
                unsaved.Enqueue(logEvent);
            }

            Enqueue(SaveUnsaved);
            Reported?.Invoke(logEvent);
        }

        private Task Enqueue(Action step)
        {
            lock (gate)
            {
                return fileWork = fileWork.ContinueWith(
                    _ => step(),
                    CancellationToken.None,
                    TaskContinuationOptions.None,
                    TaskScheduler.Default);
            }
        }

        private void LoadEarlier()
        {
            if (earlier is not null)
                return;

            var events = new List<LogEvent>();
            earlier = events;

            try
            {
                if (!File.Exists(path) && !Directory.Exists(path))
                    return;

                using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = new StreamReader(stream, Encoding.UTF8);

                while (reader.ReadLine() is { } line)
                {
                    if (line.Length > 0)
                        events.Add(Parse(line, events));
                }

                // lunch may have been cut off in the middle of a line.
                if (stream.Length > 0)
                {
                    stream.Position = stream.Length - 1;
                    startOnNewLine = stream.ReadByte() != '\n';
                }
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
            {
                TellOnceAboutFailure("Older events can't be shown, and new ones may be gone after a restart", exception);
            }
        }

        private static LogEvent Parse(string line, List<LogEvent> before)
        {
            try
            {
                if (JsonSerializer.Deserialize<LogEvent>(line, JsonOptions) is { } logEvent)
                    return logEvent;
            }
            catch (JsonException)
            {
                // Shown as a damaged entry below.
            }

            var time = before.Count > 0 ? before[^1].Time : DateTimeOffset.UnixEpoch;
            return new LogEvent(time, EventLevel.Warning, "This entry of the event log is damaged and can't be shown.");
        }

        private void SaveUnsaved()
        {
            // Has to happen before the first write, or new events would count as earlier ones.
            LoadEarlier();

            while (true)
            {
                LogEvent? next;

                lock (gate)
                {
                    if (!unsaved.TryPeek(out next))
                        return;
                }

                try
                {
                    Append(next);
                }
                catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
                {
                    // The events stay in the queue and are tried again with the next one.
                    startOnNewLine = true;
                    TellOnceAboutFailure("What happens now may be gone after a restart", exception);
                    return;
                }

                lock (gate)
                {
                    unsaved.Dequeue();
                }
            }
        }

        private void Append(LogEvent logEvent)
        {
            var line = JsonSerializer.Serialize(logEvent, JsonOptions) + "\n";
            if (startOnNewLine)
                line = "\n" + line;

            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            using (var stream = new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
            {
                stream.Write(Encoding.UTF8.GetBytes(line));
            }

            startOnNewLine = false;
        }

        private void TellOnceAboutFailure(string consequence, Exception exception)
        {
            if (toldAboutFailure)
                return;

            toldAboutFailure = true;
            Warning(
                $"The event log can't be opened or saved. {consequence}, but lunch keeps working. "
                    + $"Check that the disk isn't full and that lunch may use this file. Reason: {exception.Message}",
                file: path);
        }
    }
}
