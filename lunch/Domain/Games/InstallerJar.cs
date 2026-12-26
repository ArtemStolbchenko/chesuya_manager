using lunch.Models.Blueprints;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <summary>
    /// Does what an installer jar with a list of steps does, without starting the installer itself,
    /// which would open a window and download files by itself. The jar has:
    /// <code>
    /// install_profile.json   the steps, the tools they need, and names for the files they use
    /// version.json           how to start the game, in the format of Mojang's version file
    /// maven/                 libraries that can't be downloaded anywhere
    /// </code>
    /// </summary>
    internal static partial class InstallerJar
    {
        private const string ProfileName = "install_profile.json";
        private const string Side = "client";

        // The only step so far that downloads something.
        private const string MappingsTask = "DOWNLOAD_MOJMAPS";

        // Nothing listens there, so a step that tries to download anyway fails instead of getting
        // something unchecked.
        private static readonly string[] NoInternet =
        [
            "-Dhttp.proxyHost=127.0.0.1", "-Dhttp.proxyPort=1",
            "-Dhttps.proxyHost=127.0.0.1", "-Dhttps.proxyPort=1",
        ];

        /// <param name="what">What to call the installer in messages.</param>
        /// <exception cref="GameFilesException">It is damaged, or of a kind lunch doesn't know.</exception>
        /// <exception cref="IOException">It can't be read.</exception>
        public static LoaderPlan Read(LoaderFolders folders, string what, VersionFile minecraft)
        {
            try
            {
                using var jar = ZipFile.OpenRead(folders.Installer);
                using var profile = Open(jar, ProfileName);

                return MojangFiles.Read(profile, what, root =>
                {
                    if (root.RequiredNumber("spec") is not (0 or 1))
                        throw root.Invalid("spec", "is of a newer kind than this version of lunch knows");

                    if (root.RequiredText("minecraft") is var version && version != minecraft.Id)
                        throw new FormatException($"it is for Minecraft {version}, and the pack uses {minecraft.Id}.");

                    using var start = Open(jar, root.RequiredText("json"));
                    return MojangFiles.Read(start, what, json => new Reader(folders, minecraft, jar, root).Plan(json));
                });
            }
            catch (InvalidDataException e)
            {
                throw new GameFilesException(
                    $"{what} is damaged. Ask the blueprint's author to correct it. Reason: {e.Message}", e);
            }
        }

        /// <exception cref="GameFilesException">A step failed or made something else than it should.</exception>
        /// <exception cref="IOException">A file can't be saved.</exception>
        public static async Task InstallAsync(
            LoaderPlan plan, string java, Func<StartCommand, Task<ToolResult>> run, Action stepDone)
        {
            Directory.CreateDirectory(plan.Folders.Work);

            using (var jar = ZipFile.OpenRead(plan.Folders.Installer))
            {
                foreach (var (entry, target, sha1) in plan.Packed)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    jar.GetEntry(entry)!.ExtractToFile(target, overwrite: true);

                    if (sha1 is not null)
                        Check(target, sha1, "The loader's installer");
                }
            }

            // The steps don't always do that themselves.
            foreach (var file in plan.Made)
                Directory.CreateDirectory(Path.GetDirectoryName(file)!);

            foreach (var step in plan.Steps)
            {
                await RunAsync(step, plan.Folders.Work, java, run);
                stepDone();
            }

            if (plan.Made.FirstOrDefault(file => !File.Exists(file)) is { } missing)
                throw new GameFilesException($"The loader's installer didn't make \"{missing}\". {Advice}");
        }

        private const string Advice =
            "Try again. If it keeps failing, a virus scanner may be blocking it, or the blueprint's author has to "
                + "choose another version of the loader.";

        private static async Task RunAsync(
            LoaderStep step, string folder, string java, Func<StartCommand, Task<ToolResult>> run)
        {
            var command = new StartCommand(
                java,
                [
                    .. NoInternet,
                    "-cp",
                    string.Join(Path.PathSeparator, step.ClassPath),
                    MainClassOf(step.Jar),
                    .. step.Arguments,
                ],
                folder);
            ToolResult result;

            try
            {
                result = await run(command);
            }
            catch (Exception e) when (e is Win32Exception or InvalidOperationException)
            {
                throw new GameFilesException(
                    $"The loader can't be installed, because Windows refused to start its Java. {Advice} "
                        + $"Reason: {e.Message}",
                    e);
            }

            if (result.ExitCode != 0)
            {
                throw new GameFilesException(
                    $"The loader can't be installed, because its step \"{step.Name}\" failed (code {result.ExitCode}). "
                        + $"{Advice} Its last words: {result.LastLines}");
            }

            foreach (var (path, sha1) in step.Outputs)
                Check(path, sha1, $"The step \"{step.Name}\" of the loader's installer");
        }

        private static void Check(string path, string sha1, string maker)
        {
            if (File.Exists(path))
            {
                using var stream = File.OpenRead(path);

                if (Convert.ToHexStringLower(SHA1.HashData(stream)) == sha1)
                    return;
            }

            throw new GameFilesException($"{maker} didn't make the right \"{Path.GetFileName(path)}\". {Advice}");
        }

        private static string MainClassOf(string jarPath)
        {
            try
            {
                using var jar = ZipFile.OpenRead(jarPath);
                using var reader = new StreamReader(Open(jar, "META-INF/MANIFEST.MF"));

                // Long lines go on in the next one, after a space.
                var lines = LineBreakInValue().Replace(reader.ReadToEnd(), "").Split('\n');
                const string field = "Main-Class:";

                if (lines.FirstOrDefault(l => l.StartsWith(field, StringComparison.OrdinalIgnoreCase)) is { } line)
                    return line[field.Length..].Trim();
            }
            catch (Exception e) when (e is InvalidDataException or FormatException)
            {
                // Its hash was right, so it was always like this.
            }

            throw new GameFilesException(
                $"The loader's installer uses \"{Path.GetFileName(jarPath)}\", which isn't a program. Ask the "
                    + "blueprint's author to choose another version of the loader.");
        }

        private static Stream Open(ZipArchive jar, string name) =>
            jar.GetEntry(name.TrimStart('/'))?.Open() ?? throw new InvalidDataException($"\"{name}\" is missing in it.");

        [GeneratedRegex(@"\r?\n ")]
        private static partial Regex LineBreakInValue();

        [GeneratedRegex(@"\{([^{}]+)\}")]
        private static partial Regex Token();

        /// <summary>Reads one installer, and remembers where its files go.</summary>
        private sealed class Reader(LoaderFolders folders, VersionFile minecraft, ZipArchive jar, JsonFields profile)
        {
            private readonly Dictionary<string, WantedFile> downloads = [];
            private readonly Dictionary<string, PackedFile> packed = [];
            private readonly List<string> made = [];

            // Where the files with a name of a library are, by their path from that name.
            private readonly Dictionary<string, string> places = new(StringComparer.OrdinalIgnoreCase);

            public LoaderPlan Plan(JsonFields start)
            {
                var libraries = start.RequiredList("libraries").Where(l => MojangFiles.IsForThisSystem(l))
                    .Select(library => Add(library, folders.Libraries, isTool: false))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                foreach (var tool in profile.RequiredList("libraries").Where(l => MojangFiles.IsForThisSystem(l)))
                    Add(tool, folders.SharedLibraries, isTool: true);

                var data = profile.RequiredObject("data").AllObjects()
                    .ToDictionary(entry => entry.Name, entry => entry.Fields.RequiredText(Side));
                var steps = profile.RequiredList("processors")
                    .Where(step => step.OptionalTexts("sides")?.Contains(Side) ?? true)
                    .Select(step => ReadStep(step, data))
                    .OfType<LoaderStep>()
                    .ToList();
                var arguments = start.RequiredObject("arguments");

                return new LoaderPlan(
                    folders,
                    [.. downloads.Values],
                    [.. packed.Values],
                    steps,
                    made,
                    libraries,
                    start.RequiredText("mainClass"),
                    MojangFiles.ReadArguments(arguments, "jvm"),
                    MojangFiles.ReadArguments(arguments, "game"));
            }

            /// <summary>Returns the path of the library, inside whichever folder it goes.</summary>
            private string Add(JsonFields library, string folder, bool isTool)
            {
                var artifact = library.RequiredObject("downloads").RequiredObject("artifact");
                var path = artifact.RequiredPath("path");
                var sha1 = string.IsNullOrEmpty(artifact.OptionalText("sha1")) ? null : artifact.RequiredSha1("sha1");

                // NeoForge has its own part both in the installer and online. It isn't on the class path,
                // but the game still looks for it between the pack's libraries.
                var isPacked = jar.GetEntry($"maven/{path}") is not null;
                var isOnline = !isPacked && !string.IsNullOrEmpty(artifact.OptionalText("url"));

                // Some are needed both to install the loader and to run it.
                if (places.ContainsKey(path))
                    return path;

                var target = LoaderFolders.At(folder, path);

                if (isOnline)
                {
                    var file = new LockedFile(
                        artifact.RequiredSha1("sha1"), [new WebPlace(artifact.RequiredUrl("url"))]);
                    downloads.Add(path, new WantedFile(file, target, $"The loader's file {path}"));
                }
                else if (isPacked)
                {
                    target = LoaderFolders.At(folders.Libraries, path);
                    packed.Add(target, new PackedFile($"maven/{path}", target, sha1));
                }
                else if (isTool)
                {
                    // A step makes it, and says where it goes.
                    return path;
                }
                else
                {
                    made.Add(target);
                }

                places.Add(path, target);
                return path;
            }

            /// <summary>Null if lunch does the step itself.</summary>
            private LoaderStep? ReadStep(JsonFields step, Dictionary<string, string> data)
            {
                var arguments = step.RequiredTexts("args");
                var task = After(arguments, "--task");

                if (task == MappingsTask)
                {
                    FetchMappings(arguments, data);
                    return null;
                }

                if (task?.StartsWith("DOWNLOAD", StringComparison.OrdinalIgnoreCase) == true)
                {
                    throw new FormatException(
                        $"its step \"{task}\" downloads something in a way that this version of lunch doesn't know.");
                }

                var program = PlaceOf(step.RequiredText("jar"));
                var outputs = (step.OptionalObject("outputs")?.AllTexts() ?? [])
                    .ToDictionary(o => Fill(o.Name, data), o => Fill(o.Text, data).ToLowerInvariant());

                // The installer has a hash for the finished game too, but no step mentions it.
                foreach (var argument in arguments)
                {
                    if (argument is ['{', .. var name, '}'] && data.TryGetValue(name + "_SHA", out var sha1))
                        outputs.TryAdd(Fill(argument, data), ValueOf(sha1).ToLowerInvariant());
                }

                return new LoaderStep(
                    task ?? Path.GetFileNameWithoutExtension(program),
                    program,
                    [program, .. (step.OptionalTexts("classpath") ?? []).Select(PlaceOf)],
                    [.. arguments.Select(argument => Fill(argument, data))],
                    outputs);
            }

            /// <summary>Mojang's version file has the hash of this list, so lunch can get it safely.</summary>
            private void FetchMappings(IReadOnlyList<string> arguments, Dictionary<string, string> data)
            {
                if (After(arguments, "--side") is not { } side
                    || After(arguments, "--version") is not { } version
                    || After(arguments, "--output") is not { } output
                    || Fill(side, data) != Side
                    || Fill(version, data) != minecraft.Id
                    || CoordinateOf(output, data) is not { } path)
                {
                    throw new FormatException(
                        $"its step \"{MappingsTask}\" is of a kind that this version of lunch doesn't know.");
                }

                var file = minecraft.Mappings
                    ?? throw new FormatException("it needs Mojang's list of names, and this Minecraft has none.");
                var target = Path.Combine(folders.SharedMappings, file.Sha1 + ".txt");
                downloads.Add(path, new WantedFile(file, target, "Mojang's list of names"));
                places[path] = target;
            }

            private static string? After(IReadOnlyList<string> arguments, string name)
            {
                for (var i = 0; i + 1 < arguments.Count; i++)
                {
                    if (arguments[i] == name)
                        return arguments[i + 1];
                }

                return null;
            }

            /// <summary>The path of "[group:name:version]", also if it is behind a "{NAME}".</summary>
            private static string? CoordinateOf(string text, Dictionary<string, string> data)
            {
                if (text is ['{', .. var name, '}'] && data.TryGetValue(name, out var value))
                    text = value;

                return text is ['[', .. var coordinate, ']'] ? MavenPath.Of(coordinate) : null;
            }

            private string Fill(string text, Dictionary<string, string> data)
            {
                if (text is ['[', .. var coordinate, ']'])
                    return PlaceOf(coordinate);

                return Token().Replace(text, match => match.Groups[1].Value switch
                {
                    "SIDE" => Side,
                    "MINECRAFT_JAR" => folders.MinecraftJar,
                    "MINECRAFT_VERSION" => minecraft.Id,
                    "INSTALLER" => folders.Installer,
                    "LIBRARY_DIR" => folders.Libraries,
                    "ROOT" => folders.Work,
                    var name when data.TryGetValue(name, out var value) => ValueOf(value),
                    _ => throw new FormatException(
                        $"it asks for \"{match.Value}\", which this version of lunch doesn't know."),
                });
            }

            private string ValueOf(string value)
            {
                if (value is ['\'', .. var text, '\''])
                    return text;

                if (value is ['[', .. var coordinate, ']'])
                    return PlaceOf(coordinate);

                // Everything else is a file inside the installer.
                var entry = value.TrimStart('/');

                if (!JsonFields.IsSafePath(entry) || jar.GetEntry(entry) is null)
                    throw new FormatException($"\"{value}\" is missing in it.");

                var target = LoaderFolders.At(folders.Work, entry);
                packed.TryAdd(target, new PackedFile(entry, target, null));
                return target;
            }

            /// <summary>Whatever isn't there yet is made by a step, and belongs to the pack.</summary>
            private string PlaceOf(string coordinate)
            {
                var path = MavenPath.Of(coordinate);

                if (!places.TryGetValue(path, out var place))
                {
                    place = LoaderFolders.At(folders.Libraries, path);
                    places.Add(path, place);
                    made.Add(place);
                }

                return place;
            }
        }
    }
}
