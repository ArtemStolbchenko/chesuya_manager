using System;
using System.Collections.Generic;

namespace lunch.Models.Downloading
{
    /// <summary>How patient <see cref="Downloads"/> is. Tests use shorter times.</summary>
    /// <param name="Silence">
    /// How long a place may take to answer, and then to give each next bit of the file.
    /// </param>
    /// <param name="Pauses">How long to wait before each new try after a short failure.</param>
    /// <param name="AtOnce">How many files are fetched at the same time.</param>
    internal sealed record DownloadLimits(TimeSpan Silence, IReadOnlyList<TimeSpan> Pauses, int AtOnce)
    {
        public static DownloadLimits Default { get; } =
            new(TimeSpan.FromSeconds(30), [TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(3)], 8);
    }
}
