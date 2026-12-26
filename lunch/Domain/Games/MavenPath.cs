using lunch.Models.Blueprints;
using System;

namespace lunch.Models.Games
{
    /// <summary>The names that Java's world gives to files, and the paths that belong to them.</summary>
    internal static class MavenPath
    {
        /// <summary>
        /// Turns "group:name:version", optionally followed by ":classifier" and "@extension", into a
        /// path with / between folders.
        /// </summary>
        /// <exception cref="FormatException">It isn't such a name.</exception>
        public static string Of(string name)
        {
            var at = name.IndexOf('@');
            var extension = at < 0 ? "jar" : name[(at + 1)..];
            var parts = (at < 0 ? name : name[..at]).Split(':');

            if (parts.Length is not (3 or 4))
                throw new FormatException($"\"{name}\" isn't the name of a library.");

            var classifier = parts.Length == 4 ? "-" + parts[3] : "";
            var path = $"{parts[0].Replace('.', '/')}/{parts[1]}/{parts[2]}/{parts[1]}-{parts[2]}{classifier}.{extension}";

            return JsonFields.IsSafePath(path)
                ? path
                : throw new FormatException($"\"{name}\" can't be used as a file name.");
        }

        /// <summary>The same for all versions of a library, and different for everything else.</summary>
        public static string WithoutVersion(string path)
        {
            var parts = path.Split('/');

            if (parts.Length < 4)
                return path;

            var (name, version) = (parts[^3], parts[^2]);
            var start = $"{name}-{version}";

            return parts[^1].StartsWith(start, StringComparison.Ordinal)
                ? $"{string.Join('/', parts[..^2])}/{parts[^1][start.Length..]}"
                : path;
        }
    }
}
