using System.Linq;

namespace lunch.Models.Players
{
    /// <summary>What Minecraft accepts as a username.</summary>
    internal static class UsernameRules
    {
        private const int MinLength = 3;
        private const int MaxLength = 16;

        /// <summary>Why Minecraft wouldn't accept this username, or null if it would.</summary>
        public static string? WhyRefused(string username)
        {
            if (!username.All(c => char.IsAsciiLetterOrDigit(c) || c == '_'))
                return "A username can only have the letters A to Z, digits and underscores.";

            if (username.Length < MinLength)
                return $"A username needs at least {MinLength} characters.";

            if (username.Length > MaxLength)
                return $"A username can have at most {MaxLength} characters.";

            return null;
        }
    }
}
