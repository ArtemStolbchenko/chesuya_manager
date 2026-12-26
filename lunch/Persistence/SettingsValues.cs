using lunch.Models.Players;
using System;

namespace lunch.Persistence
{
    /// <summary>
    /// Everything lunch remembers between starts. A property that isn't in the file keeps its
    /// default, so adding one doesn't break older files.
    /// </summary>
    internal sealed record SettingsValues
    {
        private readonly string? username;

        /// <summary>The name to play with, or null if none was chosen yet.</summary>
        /// <exception cref="ArgumentException">Minecraft wouldn't accept the username.</exception>
        public string? Username
        {
            get => username;
            init
            {
                if (value is not null && UsernameRules.WhyRefused(value) is { } reason)
                    throw new ArgumentException(reason);

                username = value;
            }
        }

        /// <summary>
        /// The code of the chosen language. Null means the usual one, so that a newer lunch can have another.
        /// </summary>
        public string? Language { get; init; }

        /// <summary>
        /// The folder that <c>FolderSource</c> lists. Null means that the blueprints come from
        /// <see cref="BlueprintRepo"/>.
        /// </summary>
        public string? BlueprintFolder { get; init; }

        /// <summary>
        /// The address of the git repo that <c>GitSource</c> lists. Null means the usual one, so
        /// that a newer lunch can bring a new address.
        /// </summary>
        public string? BlueprintRepo { get; init; }
    }
}
