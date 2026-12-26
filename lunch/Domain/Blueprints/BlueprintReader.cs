using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace lunch.Models.Blueprints
{
    /// <summary>Reads and checks one blueprint folder. SPEC.md describes the format.</summary>
    internal static class BlueprintReader
    {
        public const string FileName = "blueprint.json";
        public const string FilesFolderName = "files";

        private const int SupportedFormat = 1;

        /// <exception cref="InvalidBlueprintException">The blueprint is missing, unreadable or invalid.</exception>
        public static Blueprint Read(string blueprintFolder)
        {
            var folder = new DirectoryInfo(blueprintFolder);

            try
            {
                var blueprint = Parse(folder.Name, ReadJson(folder));
                var bundled = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                CheckBundled(
                    new DirectoryInfo(Path.Combine(folder.FullName, FilesFolderName)), FilesFolderName, bundled);
                RejectBundledDownloads(blueprint.Downloads, bundled);
                return blueprint;
            }
            catch (FormatException e)
            {
                throw new InvalidBlueprintException(folder.Name, e.Message, e);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                throw new InvalidBlueprintException(folder.Name, $"its files can't be read. {e.Message}", e);
            }
        }

        private static string ReadJson(DirectoryInfo folder)
        {
            var file = Path.Combine(folder.FullName, FileName);

            return File.Exists(file)
                ? File.ReadAllText(file)
                : throw new FormatException($"{FileName} is missing.");
        }

        private static Blueprint Parse(string id, string json)
        {
            try
            {
                using var document = JsonDocument.Parse(json);
                var root = new JsonFields(document.RootElement);

                // First, because a newer format may change what every other field means.
                CheckFormat(root.RequiredNumber("formatVersion"));

                root.RejectUnknown("formatVersion", "name", "description", "minecraft", "loader", "downloads", "memoryMb");

                return new Blueprint(
                    id,
                    root.RequiredText("name"),
                    root.OptionalText("description") ?? string.Empty,
                    ReadMinecraft(root.RequiredObject("minecraft")),
                    root.OptionalObject("loader") is { } loader ? ReadLoader(loader) : null,
                    ReadDownloads(root.OptionalList("downloads") ?? []),
                    ReadMemory(root));
            }
            catch (JsonException e)
            {
                throw new FormatException($"{FileName} is not valid JSON (line {e.LineNumber + 1}).", e);
            }
            catch (InvalidOperationException e)
            {
                // JsonDocument only notices half of a "\ud83d\ude00" pair when the text is read.
                throw new FormatException($"{FileName} contains damaged text.", e);
            }
        }

        private static void CheckFormat(int format)
        {
            if (format > SupportedFormat)
            {
                throw new FormatException("it needs a newer version of lunch.");
            }

            if (format < SupportedFormat)
            {
                throw new FormatException($"\"formatVersion\" must be {SupportedFormat}.");
            }
        }

        private static LockedVersion ReadMinecraft(JsonFields fields)
        {
            fields.RejectUnknown("version", "sha1", "from");

            return new LockedVersion(ReadVersion(fields), ReadFile(fields));
        }

        private static LoaderVersion ReadLoader(JsonFields fields)
        {
            fields.RejectUnknown("type", "version", "sha1", "from");

            return new LoaderVersion(ReadFolderName(fields, "type"), ReadVersion(fields), ReadFile(fields));
        }

        private static List<Download> ReadDownloads(IReadOnlyList<JsonFields> items)
        {
            var downloads = new List<Download>();
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var fields in items)
            {
                fields.RejectUnknown("path", "sha1", "from");

                var path = ReadPath(fields);

                if (!paths.Add(path))
                {
                    throw fields.Invalid("path", $"is \"{path}\", which another download already uses");
                }

                downloads.Add(new Download(path, ReadFile(fields)));
            }

            return downloads;
        }

        private static string ReadPath(JsonFields fields)
        {
            var path = fields.RequiredText("path");

            return path.Split('/').All(name => name.Length > 0 && IsSafeOnWindows(name))
                ? path
                : throw fields.Invalid("path", "must be a place inside the pack, such as \"mods/my-mod.jar\"");
        }

        private static LockedFile ReadFile(JsonFields fields)
        {
            var sha1 = ReadSha1(fields);
            var places = fields.RequiredList("from");

            return places.Count > 0
                ? new LockedFile(sha1, places.Select(ReadPlace).ToList())
                : throw fields.Invalid("from", "must list at least one place");
        }

        private static Place ReadPlace(JsonFields fields)
        {
            if (fields.OptionalText("type") is not null)
            {
                // Its other fields can't be checked, because only a newer lunch knows them.
                return new UnknownPlace(fields.RequiredText("type"));
            }

            fields.RejectUnknown("type", "url");

            return new WebPlace(ReadUrl(fields));
        }

        private static string ReadVersion(JsonFields fields)
        {
            var version = ReadFolderName(fields, "version");

            return version.StartsWith("latest", StringComparison.OrdinalIgnoreCase)
                ? throw fields.Invalid("version", "must be an exact version, not \"latest\"")
                : version;
        }

        private static Uri ReadUrl(JsonFields fields)
        {
            return Uri.TryCreate(fields.RequiredText("url"), UriKind.Absolute, out var url)
                && url.Scheme == Uri.UriSchemeHttps
                    ? url
                    : throw fields.Invalid("url", "must be an https address");
        }

        private static string ReadSha1(JsonFields fields)
        {
            var sha1 = fields.RequiredText("sha1");

            return sha1.Length == 40 && sha1.All(char.IsAsciiHexDigit)
                ? sha1.ToLowerInvariant()
                : throw fields.Invalid("sha1", "must be 40 characters, using only 0-9 and a-f");
        }

        private static int? ReadMemory(JsonFields root)
        {
            var memory = root.OptionalNumber("memoryMb");

            return memory is null or > 0 ? memory : throw root.Invalid("memoryMb", "must be above 0");
        }

        /// <summary>
        /// Versions and loader types become folder names, so they must not be able to
        /// point anywhere else.
        /// </summary>
        private static string ReadFolderName(JsonFields fields, string name)
        {
            var text = fields.RequiredText(name);

            return IsSafeOnWindows(text)
                ? text
                : throw fields.Invalid(name, "can't be used as a folder name");
        }

        // Not Path.GetInvalidFileNameChars(), which gives a different answer on Linux,
        // where the tests run.
        private static bool IsSafeOnWindows(string name)
        {
            string[] reserved =
            [
                "CON", "PRN", "AUX", "NUL",
                "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
            ];

            return !name.Any(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c))
                && !name.StartsWith(' ')
                && !name.EndsWith(' ')
                && !name.EndsWith('.')
                && !reserved.Contains(name.Split('.')[0].TrimEnd(), StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>
        /// A link could make lunch copy from, or later write to, a place outside the
        /// blueprint and the pack. Everything else is added to <paramref name="bundled"/>,
        /// by its path inside the pack.
        /// </summary>
        private static void CheckBundled(FileSystemInfo item, string path, HashSet<string> bundled)
        {
            if (item.LinkTarget is not null)
            {
                throw new FormatException($"\"{path}\" is a link. Only normal files and folders are allowed.");
            }

            if (item is DirectoryInfo { Exists: true } folder)
            {
                foreach (var child in folder.EnumerateFileSystemInfos())
                {
                    var childPath = $"{path}/{child.Name}";
                    CheckBundled(child, childPath, bundled);
                    bundled.Add(childPath[(FilesFolderName.Length + 1)..]);
                }
            }
        }

        private static void RejectBundledDownloads(IReadOnlyList<Download> downloads, HashSet<string> bundled)
        {
            for (var i = 0; i < downloads.Count; i++)
            {
                if (bundled.Contains(downloads[i].Path))
                {
                    throw new FormatException(
                        $"\"downloads[{i}].path\" is \"{downloads[i].Path}\", which is also in \"{FilesFolderName}\".");
                }
            }
        }
    }
}
