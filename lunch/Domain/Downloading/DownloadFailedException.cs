using System;

namespace lunch.Models.Downloading
{
    /// <summary>
    /// No place had the right file. The message is written for players, names the file, and
    /// lists every place with the reason.
    /// </summary>
    internal sealed class DownloadFailedException(string message) : Exception(message);
}
