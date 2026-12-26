namespace lunch.Models.Events
{
    internal enum EventLevel
    {
        /// <summary>Normal work.</summary>
        Info,

        /// <summary>It worked, but not as intended.</summary>
        Warning,

        /// <summary>Something stopped. The message says why, and what to do about it.</summary>
        Problem,
    }
}
