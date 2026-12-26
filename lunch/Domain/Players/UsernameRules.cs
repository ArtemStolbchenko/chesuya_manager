using lunch.Languages;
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
                return Texts.Now.UsernameLetters;

            if (username.Length < MinLength)
                return Texts.Now.UsernameTooShort(MinLength);

            if (username.Length > MaxLength)
                return Texts.Now.UsernameTooLong(MaxLength);

            return null;
        }
    }
}
