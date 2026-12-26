using System;

namespace lunch.Models.Sources
{
    /// <summary>The message is written for players and can be shown as it is.</summary>
    internal sealed class SourceUnavailableException(string message, Exception? cause = null)
        : Exception(message, cause);
}
