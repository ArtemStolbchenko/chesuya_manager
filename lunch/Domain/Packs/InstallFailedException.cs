using System;

namespace lunch.Models.Packs
{
    /// <summary>The message is written for players, and says why the install stopped and what to do.</summary>
    internal sealed class InstallFailedException(string message, string? file = null, Exception? cause = null)
        : Exception(message, cause)
    {
        public string? File => file;
    }
}
