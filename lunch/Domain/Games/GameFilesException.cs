using System;

namespace lunch.Models.Games
{
    /// <summary>
    /// Mojang's lists of files can't be used. The message is written for players, and says why
    /// and what to do.
    /// </summary>
    internal sealed class GameFilesException(string message, Exception? cause = null) : Exception(message, cause);
}
