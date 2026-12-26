using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;

namespace lunch.Models.Packs
{
    /// <summary>
    /// What an update does to each file, following the "On update" table in SPEC.md. Making a plan
    /// changes nothing.
    /// </summary>
    /// <param name="Files">Goes into pack.json when the update is done.</param>
    /// <param name="Warnings">What the player should know once the update is done.</param>
    /// <param name="KeptSettings">How many settings stay as they are because the player changed them.</param>
    internal sealed record UpdatePlan(
        IReadOnlyList<FileChange> Changes,
        IReadOnlyList<PackFile> Files,
        IReadOnlyList<(string Path, string Message)> Warnings,
        int KeptSettings)
    {
        private enum Kind
        {
            /// <summary>Follows the blueprint.</summary>
            Mod,

            /// <summary>Follows the blueprint until the player changes it.</summary>
            Setting,

            /// <summary>Only written by the first install.</summary>
            Untouched,
        }

        /// <param name="gameFolder">The game folder of the installed pack.</param>
        /// <param name="before">The files in its pack.json.</param>
        /// <param name="wanted">Every file in the new blueprint.</param>
        /// <exception cref="IOException">A file of the pack can't be read.</exception>
        public static UpdatePlan Make(
            string gameFolder, IReadOnlyList<PackFile> before, IReadOnlyList<PackFile> wanted)
        {
            var known = ByPath(before);
            var stillWanted = ByPath(wanted);
            var removed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var changes = new List<FileChange>();
            var files = before.Where(f => KindOf(f.Path) == Kind.Untouched).ToList();
            var warnings = new List<(string, string)>();
            var keptSettings = 0;

            foreach (var file in before.Where(f => KindOf(f.Path) != Kind.Untouched && !stillWanted.ContainsKey(f.Path)))
            {
                var target = Path.Combine(gameFolder, file.Path);
                var isMod = KindOf(file.Path) == Kind.Mod;

                if (!File.Exists(target))
                    continue;

                if (file.IsPlayers)
                {
                    if (isMod)
                        warnings.Add((file.Path, $"The blueprint no longer has {file.Path}, but yours was kept."));
                }
                else if (Hash(target) == file.Sha1)
                {
                    changes.Add(new FileChange(file.Path, file.Sha1, null));
                    removed.Add(file.Path);
                }
                else if (isMod)
                {
                    warnings.Add((
                        file.Path,
                        $"The blueprint no longer has {file.Path}, but it was kept because it was changed on this PC. "
                            + "Delete it if you don't need it."));
                }
                else
                {
                    keptSettings++;
                }
            }

            foreach (var file in wanted.Where(f => KindOf(f.Path) != Kind.Untouched))
            {
                var target = Path.Combine(gameFolder, file.Path);
                var isMod = KindOf(file.Path) == Kind.Mod;
                var old = known.GetValueOrDefault(file.Path);

                if (Path.Exists(target))
                {
                    if (old?.Sha1 == file.Sha1)
                    {
                        // The blueprint didn't change it.
                        files.Add(old);
                        continue;
                    }

                    // Null if it is a folder.
                    var current = File.Exists(target) ? Hash(target) : null;

                    if (current == file.Sha1)
                    {
                        files.Add(file with { IsPlayers = old is null or { IsPlayers: true } });
                    }
                    else if (old is { IsPlayers: false } && current == old.Sha1)
                    {
                        changes.Add(new FileChange(file.Path, current, file.Sha1));
                        files.Add(file);
                    }
                    else
                    {
                        files.Add(file with { IsPlayers = true });

                        if (old is null)
                            warnings.Add((file.Path, InTheWay(file.Path)));
                        else if (isMod)
                            warnings.Add((
                                file.Path,
                                $"The blueprint has a new version of {file.Path}, but yours was kept because it isn't "
                                    + "the one lunch installed. To get the blueprint's version, delete yours before "
                                    + "the next update."));
                        else
                            keptSettings++;
                    }
                }
                else if (Folders(file.Path).Any(f => File.Exists(Path.Combine(gameFolder, f)) && !removed.Contains(f)))
                {
                    files.Add(file with { IsPlayers = true });
                    warnings.Add((file.Path, InTheWay(file.Path)));
                }
                else if (old is not null && !isMod)
                {
                    // Deleting a setting is a change too.
                    files.Add(file with { IsPlayers = true });
                }
                else
                {
                    changes.Add(new FileChange(file.Path, null, file.Sha1));
                    files.Add(file);
                }
            }

            return new UpdatePlan(changes, files, warnings, keptSettings);
        }

        /// <summary>
        /// Whether an update would have something to do. Files that an update never touches don't count.
        /// </summary>
        public static bool AreDifferent(IReadOnlyList<PackFile> before, IReadOnlyList<PackFile> wanted)
        {
            var known = ByPath(before.Where(f => KindOf(f.Path) != Kind.Untouched));
            var now = ByPath(wanted.Where(f => KindOf(f.Path) != Kind.Untouched));

            return known.Count != now.Count
                || now.Any(f => known.GetValueOrDefault(f.Key)?.Sha1 != f.Value.Sha1);
        }

        /// <summary>
        /// The mods and packs that lunch installed and that are missing or damaged, as the changes that bring them
        /// back. One that was replaced by something else that works is the player's choice, and so are settings.
        /// </summary>
        /// <exception cref="IOException">A file of the pack can't be read.</exception>
        public static IReadOnlyList<FileChange> FindDamage(string gameFolder, IReadOnlyList<PackFile> files)
        {
            var damage = new List<FileChange>();

            foreach (var file in files.Where(f => !f.IsPlayers && KindOf(f.Path) == Kind.Mod))
            {
                var target = Path.Combine(gameFolder, file.Path);

                if (File.Exists(target))
                {
                    var current = Hash(target);

                    if (current != file.Sha1 && IsBrokenArchive(target))
                        damage.Add(new FileChange(file.Path, current, file.Sha1));
                }
                else if (!Directory.Exists(target)
                    && !Folders(file.Path).Any(f => File.Exists(Path.Combine(gameFolder, f))))
                {
                    damage.Add(new FileChange(file.Path, null, file.Sha1));
                }
            }

            return damage;
        }

        /// <summary>Whether it should be an archive, as all mods are, but can't be unpacked.</summary>
        private static bool IsBrokenArchive(string path)
        {
            if (Path.GetExtension(path).ToLowerInvariant() is not (".jar" or ".zip"))
                return false;

            try
            {
                using var archive = ZipFile.OpenRead(path);

                foreach (var entry in archive.Entries)
                {
                    using var content = entry.Open();

                    if (Crc32(content) != entry.Crc32)
                        return true;
                }

                return false;
            }
            catch (InvalidDataException)
            {
                return true;
            }
        }

        /// <summary>The checksum in archives. .NET doesn't compare it by itself.</summary>
        private static uint Crc32(Stream content)
        {
            var buffer = new byte[81920];
            var crc = uint.MaxValue;

            while (content.Read(buffer) is > 0 and var count)
            {
                foreach (var value in buffer.AsSpan(0, count))
                    crc = (crc >> 8) ^ Crc32Table[(byte)(crc ^ value)];
            }

            return ~crc;
        }

        private static readonly uint[] Crc32Table = [.. Enumerable.Range(0, 256).Select(i =>
        {
            var value = (uint)i;

            for (var bit = 0; bit < 8; bit++)
                value = (value & 1) == 0 ? value >> 1 : (value >> 1) ^ 0xEDB88320;

            return value;
        })];

        public static string Hash(string path)
        {
            using var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            return Convert.ToHexStringLower(SHA1.HashData(file));
        }

        /// <summary>The folders a file is in, from the outside in.</summary>
        public static IEnumerable<string> Folders(string path)
        {
            for (var end = path.IndexOf('/'); end > 0; end = path.IndexOf('/', end + 1))
                yield return path[..end];
        }

        private static string InTheWay(string path) =>
            $"The blueprint now has {path}, but you already had something of your own in that place. Yours "
                + "was kept, so the pack may not work like the blueprint's.";

        private static Kind KindOf(string path) => path.Split('/')[0].ToLowerInvariant() switch
        {
            "mods" or "resourcepacks" or "shaderpacks" => Kind.Mod,
            "saves" or "screenshots" => Kind.Untouched,
            "options.txt" => Kind.Untouched,
            _ => Kind.Setting,
        };

        // Windows ignores upper and lower case in paths.
        private static Dictionary<string, PackFile> ByPath(IEnumerable<PackFile> files)
        {
            var byPath = new Dictionary<string, PackFile>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
                byPath[file.Path] = file;

            return byPath;
        }
    }
}
