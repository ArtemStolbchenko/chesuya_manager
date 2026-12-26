using System;

namespace lunch.Models.Internet
{
    /// <summary>The message is one or more full sentences for players, and says what went wrong.</summary>
    internal class NetworkException(string message, Exception? cause = null) : Exception(message, cause);

    /// <summary>
    /// This PC has no internet at all, so other servers won't work either. This is a normal
    /// answer that everything using <see cref="Network"/> has to handle.
    /// </summary>
    internal sealed class NoInternetException(Exception? cause = null)
        : NetworkException("There is no internet.", cause);
}
