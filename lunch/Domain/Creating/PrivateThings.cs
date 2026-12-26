using lunch.Languages;
using lunch.Models.Players;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace lunch.Models.Creating
{
    /// <summary>
    /// Looks for things in a file that shouldn't be in a public blueprint. It can't find everything,
    /// so the author still has to look.
    /// </summary>
    /// <param name="usernames">The players that must not be named.</param>
    internal sealed partial class PrivateThings(IEnumerable<string> usernames)
    {
        // The hosts and private networks that are the same for everyone.
        private const string NotLocal = @"(?!0\.|10\.|127\.|255\.|192\.168\.|172\.(?:1[6-9]|2\d|3[01])\.)";

        private const int MaxLines = 10;

        private readonly Regex? player = PlayerIn(usernames);

        /// <summary>The players that this game folder knows. Singleplayer worlds write such a list too.</summary>
        public static IReadOnlyList<string> UsernamesIn(string gameFolder)
        {
            var found = new List<string>();

            foreach (var name in new[] { "usercache.json", "usernamecache.json", "config/voicechat/username-cache.json" })
            {
                try
                {
                    using var stream = new FileStream(
                        Path.Combine(gameFolder, name),
                        FileMode.Open,
                        FileAccess.Read,
                        FileShare.ReadWrite | FileShare.Delete);
                    using var document = JsonDocument.Parse(stream);

                    // The first is a list of objects, and the second has names by id.
                    found.AddRange(document.RootElement.ValueKind == JsonValueKind.Array
                        ? document.RootElement.EnumerateArray().Select(p => p.GetProperty("name").GetString()!)
                        : document.RootElement.EnumerateObject().Select(p => p.Value.GetString()!));
                }
                catch (Exception e) when (e is JsonException or InvalidOperationException or KeyNotFoundException
                    or IOException or UnauthorizedAccessException)
                {
                    // Not every game folder has these.
                }
            }

            return found.Where(name => name is not null && UsernameRules.WhyRefused(name) is null).Distinct().ToList();
        }

        /// <summary>Whether a player's name or id is in a text or a path.</summary>
        public bool NamesPlayer(string text) => player?.IsMatch(text) == true;

        /// <summary>What may be private, such as "a password or key (line 3)". Never has the thing itself.</summary>
        public static IReadOnlyList<string> FindIn(string text)
        {
            var found = new List<string>();
            Look(Secret(), Texts.Now.PasswordOrKey);
            Look(ServerAddress(), Texts.Now.ServerAddress);
            Look(UserFolder(), Texts.Now.WindowsUserFolder);
            return found;

            void Look(Regex pattern, string what)
            {
                // All of them, because a harmless one can come before the one that matters.
                var lines = new List<int>();
                var (line, position) = (1, 0);

                foreach (var match in pattern.EnumerateMatches(text))
                {
                    line += text.AsSpan(position, match.Index - position).Count('\n');
                    position = match.Index;

                    if (lines.LastOrDefault() != line)
                        lines.Add(line);
                }

                if (lines.Count == 1)
                    found.Add(Texts.Now.OnLine(what, lines[0]));
                else if (lines.Count > MaxLines)
                    found.Add(Texts.Now.OnLines(what, $"{string.Join(", ", lines.Take(MaxLines))}, +{lines.Count - MaxLines}"));
                else if (lines.Count > 1)
                    found.Add(Texts.Now.OnLines(what, string.Join(", ", lines)));
            }
        }

        private static Regex? PlayerIn(IEnumerable<string> usernames)
        {
            var words = usernames
                .SelectMany(name => new[]
                {
                    Regex.Escape(name),
                    $"(?i:{OfflinePlayer.IdOf(name):D})",
                    $"(?i:{OfflinePlayer.IdOf(name):N})",
                })
                .Distinct()
                .ToList();

            return words.Count > 0 ? new Regex($"(?<![A-Za-z0-9_])(?:{string.Join('|', words)})(?![A-Za-z0-9_])") : null;
        }

        [GeneratedRegex(
            """(?:password|passwd|secret|token|api[-_ ]?key|private[-_ ]?key|credential)[\w-]*["']?[ \t]*[:=][ \t]*["']?(?!true\b|false\b|null\b)[^\s"',;#{}\[\]]{6,}|discord(?:app)?\.com/api/webhooks/""",
            RegexOptions.IgnoreCase)]
        private static partial Regex Secret();

        [GeneratedRegex(
            @"(?<![\w.])" + NotLocal + @"(?:(?:25[0-5]|2[0-4]\d|1?\d?\d)\.){3}(?:25[0-5]|2[0-4]\d|1?\d?\d)(?![\w.])"
                + @"|(?<![\w.-])[a-z0-9-]+(?:\.[a-z0-9-]+)*\.[a-z]{2,}:\d{4,5}(?!\w)",
            RegexOptions.IgnoreCase)]
        private static partial Regex ServerAddress();

        [GeneratedRegex(@"\b[a-z]:[\\/]+users[\\/]+(?!public\b)[^\\/\s""]+", RegexOptions.IgnoreCase)]
        private static partial Regex UserFolder();
    }
}
