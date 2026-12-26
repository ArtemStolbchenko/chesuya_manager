using System;
using System.Globalization;

namespace lunch.Models.Events
{
    /// <summary>One thing lunch did, or one thing that went wrong.</summary>
    internal sealed record LogEvent(
        DateTimeOffset Time,
        EventLevel Level,
        string Message,
        string? Pack = null,
        string? File = null)
    {
        public string TimeText =>
            Time.LocalDateTime.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        /// <summary>The pack and file the event is about, or null if it names neither.</summary>
        public string? About => (Pack, File) switch
        {
            (null, null) => null,
            (_, null) => $"Pack: {Pack}",
            (null, _) => $"File: {File}",
            _ => $"Pack: {Pack}, file: {File}",
        };

        public string ToText() =>
            $"{TimeText}  {Level}  {Message}" + (About is null ? "" : $" ({About})");
    }
}
