using System;
using Xunit;

namespace lunch.Tests
{
    /// <summary>
    /// A test that uses the real internet. It is skipped unless LUNCH_REAL_SERVERS is 1, so that a
    /// server that is down never blocks a pull request.
    /// </summary>
    internal sealed class RealServersFactAttribute : FactAttribute
    {
        public RealServersFactAttribute()
        {
            if (Environment.GetEnvironmentVariable("LUNCH_REAL_SERVERS") != "1")
                Skip = "Uses the real servers. Set LUNCH_REAL_SERVERS=1 to run it.";
        }
    }
}
