using lunch.Models.Blueprints;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Creating
{
    /// <summary>
    /// Turns a game folder into a blueprint. Only reads the game folder, and publishes nothing.
    /// Reports what it did and what went wrong to the event log.
    /// </summary>
    internal sealed class BlueprintMaker(
        Modrinth modrinth, OfficialVersions versions, Settings settings, EventLog eventLog)
    {
        /// <summary>GitHub refuses files that are larger.</summary>
        internal const long GitHubLimit = 100 * 1024 * 1024;

        // Larger ones are hardly ever settings, and are copied without looking inside.
        private const int LookInsideLimit = 10 * 1024 * 1024;

        private const int HashAtOnce = 4;

        // Everything else is copied too, but the author is asked to look at it.
        private static readonly HashSet<string> UsualPlaces = new(StringComparer.OrdinalIgnoreCase)
        {
            "mods", "resourcepacks", "shaderpacks", "config", "defaultconfigs", "kubejs", "scripts", "datapacks",
            "options.txt", "optionsof.txt", "optionsshaders.txt",
        };

        private static readonly HashSet<string> SharedFolders =
            new(StringComparer.OrdinalIgnoreCase) { "mods", "resourcepacks", "shaderpacks" };

        // Nothing readable is in these, and random bytes could look like a name.
        private static readonly HashSet<string> Unreadable = new(StringComparer.OrdinalIgnoreCase)
        {
            ".jar", ".zip", ".gz", ".7z", ".rar", ".png", ".jpg", ".jpeg", ".gif", ".webp", ".ogg", ".mp3", ".wav",
            ".ttf", ".otf", ".dll", ".so", ".dylib", ".exe", ".class",
        };

        /// <summary>
        /// Makes the blueprint completely or not at all. Returns null if that failed, after reporting
        /// why. Works in the background.
        /// </summary>
        public Task<MadeBlueprint?> MakeAsync(BlueprintWish wish, IProgress<MakeProgress>? progress = null) =>
            Task.Run(() => TryMakeAsync(wish, progress));

        private async Task<MadeBlueprint?> TryMakeAsync(BlueprintWish wish, IProgress<MakeProgress>? progress)
        {
            try
            {
                var made = await MakeOrThrowAsync(wish, progress);
                eventLog.Info(
                    string.Join("\n\n", made.Others.Select(section => section.ToString()).Prepend(made.Summary)),
                    pack: wish.Id,
                    file: made.Folder);

                if (made.ToCheck.Count > 0)
                {
                    eventLog.Warning(
                        $"Check these things in \"{made.Folder}\" before you publish {wish.Name}.\n\n"
                            + string.Join("\n\n", made.ToCheck),
                        pack: wish.Id,
                        file: made.Folder);
                }

                return made;
            }
            catch (Exception e)
                when (e is MakeFailedException or GameFilesException or InvalidBlueprintException)
            {
                Report(e.Message);
            }
            catch (NetworkException e)
            {
                Report(e is NoInternetException
                    ? "There is no internet, and lunch needs it to look up the versions and mods. Connect and try again."
                    : $"The official address of Minecraft or NeoForge can't be looked up. Try again later. Reason: {e.Message}");
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                Report($"A file can't be read or saved. Close the game and other programs that use it, check that the "
                    + $"disk isn't full, and try again. Reason: {e.Message}");
            }

            return null;

            void Report(string reason) =>
                eventLog.Problem($"The blueprint of {wish.Name} wasn't made. {reason}", pack: wish.Id);
        }

        private async Task<MadeBlueprint> MakeOrThrowAsync(BlueprintWish wish, IProgress<MakeProgress>? progress)
        {
            var saveIn = Path.GetFullPath(wish.SaveIn);
            var target = Path.Combine(saveIn, FolderSource.BlueprintsFolderName, wish.Id);
            Check(wish, saveIn, target);

            progress?.Report(new MakeProgress("Looking up the versions", 0, 0));
            var minecraft = await versions.FindMinecraftAsync(wish.Minecraft);
            var loader = wish.NeoForge is null
                ? null
                : await versions.FindLoaderAsync(NeoForge.LoaderType, wish.NeoForge, wish.Minecraft);

            var scan = FolderScan.Of(wish.From.Path);
            var (downloads, files) = await SplitAsync(scan.Files, progress);
            var blueprint = new Blueprint(
                wish.Id, wish.Name, wish.From.Description ?? "", minecraft, loader, downloads, wish.From.MemoryMb);

            // Next to the target, so that moving it there can't fail halfway. Not inside "blueprints",
            // where it would be listed if lunch is closed now.
            var unfinished = Path.Combine(saveIn, $".lunch-{Guid.NewGuid():N}");

            try
            {
                var folder = Path.Combine(unfinished, wish.Id);
                Directory.CreateDirectory(folder);
                var player = (await settings.ReadAsync()).Username;
                var privateThings = new PrivateThings(
                    [.. PrivateThings.UsernamesIn(wish.From.Path), .. player is null ? [] : new[] { player }]);
                var copied = Copy(files, Path.Combine(folder, BlueprintReader.FilesFolderName), privateThings, progress);
                BlueprintWriter.Write(blueprint, folder);

                // What lunch can't read back must never be saved.
                blueprint = BlueprintReader.Read(folder);
                MoveIntoPlace(folder, target);

                return new MadeBlueprint(target, blueprint, ToCheck(copied, scan), Others(blueprint, copied, scan));
            }
            finally
            {
                TryDelete(unfinished);
            }
        }

        private static void Check(BlueprintWish wish, string saveIn, string target)
        {
            if (wish.From.Problem is { } problem)
                throw new MakeFailedException(problem);

            if (!JsonFields.IsSafePath(wish.Id) || wish.Id.Contains('/'))
            {
                throw new MakeFailedException(
                    $"\"{wish.Id}\" can't be the name of a folder. Use letters, digits and dashes.");
            }

            if (IsInside(saveIn, wish.From.Path))
            {
                throw new MakeFailedException(
                    "It can't be saved inside the game folder, because lunch leaves that as it is. Choose another "
                        + "folder to save it in.");
            }

            if (Path.Exists(target))
            {
                throw new MakeFailedException(
                    $"There already is something in \"{target}\". lunch doesn't replace it, because you may have "
                        + "changed it by hand. Move or delete it first, or choose another folder name.");
            }
        }

        private static bool IsInside(string path, string folder)
        {
            var relative = Path.GetRelativePath(folder, path);

            return relative == "."
                || (!Path.IsPathRooted(relative) && relative.Split(Path.DirectorySeparatorChar)[0] != "..");
        }

        /// <summary>Asks Modrinth which files it has. The others have to be in the blueprint itself.</summary>
        private async Task<(IReadOnlyList<Download> Downloads, IReadOnlyList<FoundFile> Files)> SplitAsync(
            IReadOnlyList<FoundFile> found, IProgress<MakeProgress>? progress)
        {
            var archives = found.Where(file => file.IsArchive).ToList();
            var hashes = new string[archives.Count];
            var reporting = new Lock();
            var finished = 0;
            progress?.Report(new MakeProgress("Reading mods and packs", 0, archives.Count));

            await Parallel.ForAsync(0, archives.Count, new ParallelOptions { MaxDegreeOfParallelism = HashAtOnce }, (i, _) =>
            {
                hashes[i] = Reading(archives[i].Path, () => UpdatePlan.Hash(archives[i].Source.FullName));

                lock (reporting)
                    progress?.Report(new MakeProgress("Reading mods and packs", ++finished, archives.Count));

                return ValueTask.CompletedTask;
            });

            IReadOnlyDictionary<string, WebPlace> known;

            try
            {
                progress?.Report(new MakeProgress("Asking Modrinth which mods it has", 0, 0));
                known = await modrinth.FindAsync(hashes);
            }
            catch (NetworkException e) when (e is not NoInternetException)
            {
                // Going on would put every mod into the blueprint itself, and that may end up in public.
                throw new MakeFailedException(
                    $"Modrinth can't be asked which mods it has. Try again later. Reason: {e.Message}", e);
            }

            var downloads = new Dictionary<FoundFile, Download>();

            foreach (var (file, sha1) in archives.Zip(hashes))
            {
                // Windows allows a few names that blueprints don't, such as one that starts with a space.
                if (known.TryGetValue(sha1, out var place) && JsonFields.IsSafePath(file.Path))
                    downloads[file] = new Download(file.Path, new LockedFile(sha1, [place]));
            }

            return ([.. downloads.Values], found.Where(file => !downloads.ContainsKey(file)).ToList());
        }

        private static List<CopiedFile> Copy(
            IReadOnlyList<FoundFile> files, string folder, PrivateThings privateThings, IProgress<MakeProgress>? progress)
        {
            var copied = new List<CopiedFile>();

            foreach (var file in files)
            {
                progress?.Report(new MakeProgress("Copying the other files", copied.Count, files.Count));
                var target = Path.Combine(folder, file.Path.Replace('/', Path.DirectorySeparatorChar));
                copied.Add(Reading(file.Path, () => Copy(file, target, privateThings)));
            }

            return copied;
        }

        private static CopiedFile Copy(FoundFile file, string target, PrivateThings privateThings)
        {
            if (privateThings.NamesPlayer(file.Path))
                return CopiedFile.Not(file.Path, "has a player's name");

            using var input = new FileStream(
                file.Source.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);

            if (IsMinecraft(input))
                return CopiedFile.Not(file.Path, "has Minecraft's own code");

            input.Position = 0;
            var notes = new List<string>();
            var text = default(string);
            var isReadable = !Unreadable.Contains(Path.GetExtension(file.Path));

            if (isReadable && input.Length > LookInsideLimit)
            {
                notes.Add("too large for lunch to look inside");
            }
            else if (isReadable)
            {
                // Latin1 has a letter for every byte, so nothing gets lost.
                using var reader = new StreamReader(input, Encoding.Latin1, false, bufferSize: -1, leaveOpen: true);
                text = reader.ReadToEnd();

                if (file.Path.Equals("options.txt", StringComparison.OrdinalIgnoreCase))
                    text = WithoutLastServer(text);

                if (privateThings.NamesPlayer(text))
                    return CopiedFile.Not(file.Path, "has a player's name in it");

                notes.AddRange(PrivateThings.FindIn(text));
            }

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            using var output = new FileStream(target, FileMode.CreateNew, FileAccess.ReadWrite, FileShare.None);

            if (text is not null)
                output.Write(Encoding.Latin1.GetBytes(text));
            else
                input.CopyTo(output);

            output.Position = 0;
            var sha1 = file.IsArchive ? Convert.ToHexStringLower(SHA1.HashData(output)) : null;
            return new CopiedFile(file.Path, output.Length, sha1, notes, null);
        }

        /// <summary>Minecraft remembers the address that was typed last among its settings.</summary>
        private static string WithoutLastServer(string options) => string.Concat(
            options.Split('\n').Select((line, i) => i == 0 ? line : "\n" + line)
                .Where(line => !line.TrimStart('\n').StartsWith("lastServer:", StringComparison.Ordinal)));

        /// <summary>Whether it is the game, also if it was renamed or changed by a loader.</summary>
        private static bool IsMinecraft(Stream file)
        {
            // Every zip starts with PK, and a jar is a zip.
            if (file.ReadByte() != 'P' || file.ReadByte() != 'K')
                return false;

            try
            {
                using var zip = new ZipArchive(file, ZipArchiveMode.Read, leaveOpen: true);
                return zip.GetEntry("net/minecraft/client/main/Main.class") is not null;
            }
            catch (InvalidDataException)
            {
                return false;
            }
        }

        private static List<MadeSection> ToCheck(IReadOnlyList<CopiedFile> all, FolderScan scan)
        {
            var copied = all.Where(file => file.LeftOutBecause is null).ToList();
            var sections = new List<MadeSection>();

            // Settings of a shader pack are next to it, and belong to the player.
            Add(
                "Not on Modrinth",
                "Their authors may not allow sharing them, and a public repo shares them with everyone. If you aren't "
                    + "sure about one, delete it from \"files\". Then add it to \"downloads\" in blueprint.json with its "
                    + "sha1 and an official address, or put Modrinth's file of the same mod into your game and make the "
                    + "blueprint again.",
                [
                    .. copied.Where(f => f.Sha1 is not null).Select(f => $"{f.Path} (sha1 {f.Sha1})"),
                    .. Group(copied
                        .Where(f => f.Sha1 is null && SharedFolders.Contains(f.TopFolder) && f.Path.Count(c => c == '/') > 1)
                        .Select(f => f.Path)),
                ]);
            Add(
                "Larger than GitHub allows",
                "GitHub refuses files over 100 MB, so publishing will fail. Delete them from \"files\", and add them "
                    + "to \"downloads\" in blueprint.json with their sha1 and an address.",
                copied.Where(f => f.Length > GitHubLimit).Select(f => $"{f.Path}, {f.Length / 1024 / 1024} MB"));
            Add(
                "May have something private in them",
                "Open them and remove what others shouldn't see. lunch can't find everything, so also look at the "
                    + "other settings.",
                copied.Where(f => f.Notes.Count > 0).Select(f => $"{f.Path}: {string.Join(", ", f.Notes)}"));
            Add(
                "Left out because of a player's name",
                "If the pack needs one of them, copy it to \"files\" yourself and remove the name.",
                all.Where(f => f.LeftOutBecause is not null).Select(f => $"{f.Path}: {f.LeftOutBecause}"));
            Add(
                "In an unusual place",
                "lunch doesn't know what these are for. Delete them from \"files\" if the pack doesn't need them.",
                Group(copied.Where(f => !UsualPlaces.Contains(f.TopFolder)).Select(f => f.Path)));
            Add(
                "From a shared folder",
                "These folders are links, so they can also have things from your other packs. Remove what this pack "
                    + "doesn't need, from \"files\" and from \"downloads\" in blueprint.json.",
                scan.Links.Select(link => $"{link.Path} is really {link.Target}"));
            return sections;

            void Add(string title, string advice, IEnumerable<string> lines)
            {
                if (lines.ToList() is { Count: > 0 } list)
                    sections.Add(new MadeSection(title, advice, list));
            }
        }

        private static List<MadeSection> Others(
            Blueprint blueprint, IReadOnlyList<CopiedFile> copied, FolderScan scan) =>
        [
            new("Downloaded from Modrinth", null, blueprint.Downloads.Select(d => d.Path).ToList()),
            new(
                "Copied into \"files\"",
                null,
                Group(copied.Where(f => f.LeftOutBecause is null).Select(f => f.Path))),
            new(
                "Left out",
                "If the pack needs one of these after all, copy it to \"files\" yourself.",
                scan.LeftOut.Select(item => $"{item.Path}: {item.Reason}").ToList()),
        ];

        /// <summary>
        /// Shows a folder inside "mods", "config" and so on as one line, because an unpacked pack can
        /// have thousands of files.
        /// </summary>
        private static List<string> Group(IEnumerable<string> paths) =>
        [
            .. from path in paths
               let parts = path.Split('/')
               group path by parts.Length > 2 ? $"{parts[0]}/{parts[1]}/" : path into place
               select place.Key.EndsWith('/')
                   ? $"{place.Key} ({place.Count()} {(place.Count() == 1 ? "file" : "files")})"
                   : place.Key,
        ];

        /// <summary>Names the file, because the message of Windows doesn't always.</summary>
        private static T Reading<T>(string path, Func<T> use)
        {
            try
            {
                return use();
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                throw new MakeFailedException(
                    $"{path} can't be read or copied. Close the game and other programs that use it, check that the "
                        + $"disk isn't full, and try again. Reason: {e.Message}",
                    e);
            }
        }

        /// <summary>
        /// Windows refuses to move a folder while a virus scanner is still looking at the new files in
        /// it, so this doesn't give up right away.
        /// </summary>
        private static void MoveIntoPlace(string folder, string target)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(target)!);

            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    Directory.Move(folder, target);
                    return;
                }
                catch (Exception e)
                    when (attempt < 20 && !Path.Exists(target) && e is (IOException or UnauthorizedAccessException))
                {
                    Thread.Sleep(100);
                }
            }
        }

        private void TryDelete(string folder)
        {
            try
            {
                if (Directory.Exists(folder))
                    Directory.Delete(folder, recursive: true);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                eventLog.Warning(
                    $"What is left of making a blueprint couldn't be deleted. Delete it yourself, so that it isn't "
                        + $"published by accident. Reason: {e.Message}",
                    file: folder);
            }
        }

        /// <param name="Sha1">Only for mods and packs, because the author may need it to turn them into downloads.</param>
        /// <param name="LeftOutBecause">Null if it was copied.</param>
        private sealed record CopiedFile(
            string Path, long Length, string? Sha1, IReadOnlyList<string> Notes, string? LeftOutBecause)
        {
            public string TopFolder => Path.Split('/')[0];

            public static CopiedFile Not(string path, string reason) => new(path, 0, null, [], reason);
        }

        /// <summary>The message is written for players.</summary>
        private sealed class MakeFailedException(string message, Exception? cause = null) : Exception(message, cause);
    }
}
