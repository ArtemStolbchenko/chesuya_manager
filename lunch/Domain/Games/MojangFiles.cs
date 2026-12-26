using lunch.Models.Blueprints;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace lunch.Models.Games
{
    /// <summary>A file of the game, by where it goes in one of the shared folders.</summary>
    /// <param name="Path">With / between folders.</param>
    internal sealed record GameFile(string Path, LockedFile File);

    /// <summary>What Mojang's version file says is needed to run one version.</summary>
    /// <param name="Libraries">Only what 64-bit Windows needs. All of them go on the class path.</param>
    /// <param name="JavaComponent">Mojang's name for a kind of Java, such as "java-runtime-gamma".</param>
    /// <param name="Type">Such as "release".</param>
    /// <param name="MainClass">Where Java starts the game.</param>
    /// <param name="JavaArguments">
    /// Go before the main class. In both lists, <see cref="StartCommand"/> still has to fill in
    /// placeholders such as "${classpath}".
    /// </param>
    /// <param name="GameArguments">Go after the main class.</param>
    /// <param name="Mappings">Mojang's list of the real names in the game's code, which loaders need.</param>
    internal sealed record VersionFile(
        string Id,
        LockedFile Jar,
        IReadOnlyList<GameFile> Libraries,
        LockedFile AssetIndex,
        string JavaComponent,
        string Type,
        string MainClass,
        IReadOnlyList<string> JavaArguments,
        IReadOnlyList<string> GameArguments,
        LockedFile? Mappings = null);

    /// <summary>
    /// Reads the files in which Mojang lists other files. Always chooses what 64-bit Windows
    /// needs, also when lunch or its tests run on something else.
    /// </summary>
    internal static class MojangFiles
    {
        private const string System = "windows";
        private const string Architecture = "x86_64";

        // The only version of Windows that Mojang's rules ask for. It also fits Windows 11, and
        // lunch doesn't run on anything older.
        private const string SystemVersion = "^10\\.";

        /// <exception cref="GameFilesException">The file is damaged, or of a kind lunch doesn't know.</exception>
        public static VersionFile ReadVersion(string path) => Read(path, "Mojang's version file", root =>
        {
            var libraries = root.RequiredList("libraries").Where(l => IsForThisSystem(l)).Select(ReadLibrary);
            var arguments = root.RequiredObject("arguments");
            var downloads = root.RequiredObject("downloads");

            return new VersionFile(
                root.RequiredText("id"),
                ReadFile(downloads.RequiredObject("client")),
                WithoutDuplicates(libraries),
                ReadFile(root.RequiredObject("assetIndex")),
                root.RequiredObject("javaVersion").RequiredText("component"),
                root.RequiredText("type"),
                root.RequiredText("mainClass"),
                ReadArguments(arguments, "jvm"),
                ReadArguments(arguments, "game"),
                downloads.OptionalObject("client_mappings") is { } mappings ? ReadFile(mappings) : null);
        });

        /// <summary>The sounds, languages and so on. Their paths are made from their hashes.</summary>
        /// <exception cref="GameFilesException">The file is damaged, or of a kind lunch doesn't know.</exception>
        public static IReadOnlyList<GameFile> ReadAssets(string path) => Read(path, "Mojang's list of assets", root =>
            WithoutDuplicates(root.RequiredObject("objects").AllObjects().Select(asset =>
            {
                var sha1 = asset.Fields.RequiredSha1("hash");
                var assetPath = $"{sha1[..2]}/{sha1}";
                var url = new Uri($"https://resources.download.minecraft.net/{assetPath}");
                return new GameFile(assetPath, new LockedFile(sha1, [new WebPlace(url)]));
            })));

        /// <exception cref="GameFilesException">The file is damaged, or of a kind lunch doesn't know.</exception>
        public static IReadOnlyList<GameFile> ReadJava(string path) => Read(path, "Mojang's list of Java's files", root =>
        {
            var files = new List<GameFile>();

            foreach (var (filePath, fields) in root.RequiredObject("files").AllObjects())
            {
                var type = fields.RequiredText("type");

                if (type == "directory")
                    continue;

                if (type != "file")
                    throw fields.Invalid("type", $"is \"{type}\", which isn't used on Windows");

                if (!JsonFields.IsSafePath(filePath))
                    throw new FormatException($"\"{filePath}\" can't be used as a file name.");

                files.Add(new GameFile(filePath, ReadFile(fields.RequiredObject("downloads").RequiredObject("raw"))));
            }

            return WithoutDuplicates(files);
        });

        private static GameFile ReadLibrary(JsonFields library)
        {
            // Such a library has to be unpacked before every start. Mojang stopped using them in 1.19.
            if (library.OptionalObject("natives") is not null)
                throw new FormatException("this Minecraft is older than 1.19, and lunch can't run those yet.");

            var artifact = library.RequiredObject("downloads").RequiredObject("artifact");
            return new GameFile(artifact.RequiredPath("path"), ReadFile(artifact));
        }

        public static List<string> ReadArguments(JsonFields arguments, string name) =>
            arguments.RequiredMixedList(name)
                .SelectMany(argument => argument switch
                {
                    { Text: { } text } => [text],
                    { Fields: { } fields } when IsForThisSystem(fields, isArgument: true) => fields.RequiredTexts("value"),
                    _ => [],
                })
                .ToList();

        private static LockedFile ReadFile(JsonFields fields) =>
            new(fields.RequiredSha1("sha1"), [new WebPlace(fields.RequiredUrl("url"))]);

        /// <summary>No rules means yes. Otherwise the last rule that fits decides, and none means no.</summary>
        /// <param name="isArgument">Rules for arguments can say more than those for libraries.</param>
        public static bool IsForThisSystem(JsonFields item, bool isArgument = false)
        {
            if (item.OptionalList("rules") is not { } rules)
                return true;

            var allowed = false;

            foreach (var rule in rules)
            {
                // Guessing what an unknown rule means could leave out a file the game needs.
                rule.RejectUnknown(isArgument ? ["action", "os", "features"] : ["action", "os"]);
                var action = rule.RequiredText("action");

                if (action is not ("allow" or "disallow"))
                    throw rule.Invalid("action", "must be \"allow\" or \"disallow\"");

                // Extras that a launcher can offer, such as the demo or a window size. lunch has none.
                if (rule.OptionalObject("features") is not null)
                    continue;

                if (rule.OptionalObject("os") is { } os)
                {
                    if (os.OptionalText("name") is { } name && name != System)
                        continue;

                    os.RejectUnknown(isArgument ? ["name", "arch", "version"] : ["name", "arch"]);

                    if (os.OptionalText("version") is not (null or SystemVersion))
                        throw os.Invalid("version", "is a version of Windows that lunch doesn't know");

                    if (os.OptionalText("arch") is { } arch && arch != Architecture)
                        continue;
                }

                allowed = action == "allow";
            }

            return allowed;
        }

        /// <summary>Different names may stand for the same file, but one path can't hold two files.</summary>
        private static List<GameFile> WithoutDuplicates(IEnumerable<GameFile> files)
        {
            var byPath = new Dictionary<string, GameFile>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                if (!byPath.TryAdd(file.Path, file) && byPath[file.Path].File.Sha1 != file.File.Sha1)
                    throw new FormatException($"it lists two different files for \"{file.Path}\".");
            }

            return [.. byPath.Values];
        }

        private static T Read<T>(string path, string what, Func<JsonFields, T> read)
        {
            using var stream = File.OpenRead(path);
            return Read(stream, what, read);
        }

        /// <param name="what">What to call the file in messages.</param>
        /// <param name="read">Can throw a <see cref="FormatException"/>.</param>
        /// <exception cref="GameFilesException">The file is damaged, or of a kind lunch doesn't know.</exception>
        public static T Read<T>(Stream stream, string what, Func<JsonFields, T> read)
        {
            try
            {
                using var document = JsonDocument.Parse(stream);
                return read(new JsonFields(document.RootElement));
            }
            catch (Exception e) when (e is FormatException or JsonException or InvalidOperationException)
            {
                // The hash was right, so downloading it again wouldn't help.
                throw new GameFilesException(
                    $"{what} can't be used. Ask the blueprint's author to check its versions, or "
                        + $"get a newer lunch. Reason: {e.Message}",
                    e);
            }
        }
    }
}
