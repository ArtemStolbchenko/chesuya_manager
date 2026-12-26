using lunch.Languages;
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

        public string LevelText => Level switch
        {
            EventLevel.Info => Texts.Now.Info,
            EventLevel.Warning => Texts.Now.Warning,
            _ => Texts.Now.Problem,
        };

        /// <summary>The pack and file the event is about, or null if it names neither.</summary>
        public string? About => (Pack, File) switch
        {
            (null, null) => null,
            ({ } pack, null) => Texts.Now.AboutPack(pack),
            (null, { } file) => Texts.Now.AboutFile(file),
            var (pack, file) => Texts.Now.AboutPackAndFile(pack, file),
        };

        public string ToText() =>
            $"{TimeText}  {LevelText}  {Message}" + (About is null ? "" : $" ({About})");
    }
}
