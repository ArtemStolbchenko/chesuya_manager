using lunch.Languages;
using System;

namespace lunch.Models.Internet
{
    /// <summary>The message is one or more full sentences for players, and says what went wrong.</summary>
    /// <param name="mayPass">Whether trying again soon could help. A final answer won't change.</param>
    internal class NetworkException(string message, Exception? cause = null, bool mayPass = true)
        : Exception(message, cause)
    {
        public bool MayPass { get; } = mayPass;
    }

    /// <summary>
    /// This PC has no internet at all, so other servers won't work either. This is a normal
    /// answer that everything using <see cref="Network"/> has to handle.
    /// </summary>
    internal sealed class NoInternetException(Exception? cause = null)
        : NetworkException(Texts.Now.NoInternet, cause);
}
