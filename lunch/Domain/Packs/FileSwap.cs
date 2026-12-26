using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace lunch.Models.Packs
{
    /// <param name="Path">Inside the game folder, with / between folders.</param>
    /// <param name="OldSha1">The file that has to go, or null if there is none.</param>
    /// <param name="NewSha1">The file that takes its place, or null if there is none.</param>
    internal sealed record FileChange(string Path, string? OldSha1, string? NewSha1);

    /// <param name="NewFolders">The folders that didn't exist before, from the outside in.</param>
    /// <param name="ReplacesVersions">Whether the pack also gets another folder with its Minecraft and loader.</param>
    internal sealed record FileSwapList(
        IReadOnlyList<FileChange> Changes, IReadOnlyList<string> NewFolders, bool ReplacesVersions = false);

    /// <summary>
    /// Changes the files of an installed pack all at once, or not at all.
    ///
    /// Everything is prepared elsewhere and then becomes the folder "update" in the pack. Old files
    /// are moved into it and new ones out of it, and nothing is deleted. Moving the new pack.json out
    /// is the last step and makes the update final. So while there is a pack.json in "update", the
    /// swap isn't done, and <see cref="Undo"/> can put everything back, also after a crash and also
    /// if it was cut off itself.
    /// </summary>
    /// <param name="move">See <see cref="Move"/>.</param>
    internal sealed class FileSwap(string packFolder, Action<string, string, bool> move)
    {
        public const string ListFileName = "changes.json";

        private const string OldFolderName = "old";
        private const string OldVersionsFolderName = "old-versions";

        public string Folder { get; } = Path.Combine(packFolder, "update");

        public bool IsUnfinished => File.Exists(NewRecord);

        private string NewRecord => Path.Combine(Folder, Pack.RecordFileName);

        private string GameFolder => Path.Combine(packFolder, Pack.GameFolderName);

        private string Versions => Path.Combine(packFolder, Pack.VersionsFolderName);

        private string NewVersions => Path.Combine(Folder, Pack.VersionsFolderName);

        private string OldVersions => Path.Combine(Folder, OldVersionsFolderName);

        /// <summary>Moves a file or a whole folder, and replaces an existing file only if the last value is true.</summary>
        public static void Move(string from, string to, bool replace)
        {
            if (Directory.Exists(from))
                Directory.Move(from, to);
            else
                File.Move(from, to, replace);
        }

        /// <param name="prepared">
        /// A folder with the new files in "game", the new pack.json and the list of changes. Also "versions",
        /// if that is replaced.
        /// </param>
        /// <exception cref="InstallFailedException">
        /// A file is in use or was changed in the meantime. Call <see cref="Undo"/>.
        /// </exception>
        public void Do(string prepared, FileSwapList list)
        {
            // Finds most files that are in use before anything has changed. The game may allow
            // moving its files while it runs, but not this.
            foreach (var change in list.Changes.Where(c => c.OldSha1 is not null))
            {
                InPack(change.Path, () => new FileStream(
                    InGame(change), FileMode.Open, FileAccess.Read, FileShare.None).Dispose());
            }

            InPack(null, () => Directory.Move(prepared, Folder));

            foreach (var change in list.Changes.Where(c => c.OldSha1 is not null))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Old(change))!);
                InPack(change.Path, () => move(InGame(change), Old(change), false));

                if (UpdatePlan.Hash(Old(change)) != change.OldSha1)
                {
                    throw new InstallFailedException(
                        "One of the pack's files was changed during the update. Close Minecraft if it is "
                            + "running, and try again.",
                        change.Path);
                }
            }

            if (list.ReplacesVersions)
            {
                // One that is missing completely can be repaired too.
                if (Directory.Exists(Versions))
                    InPack(Pack.VersionsFolderName, () => move(Versions, OldVersions, false));

                InPack(Pack.VersionsFolderName, () => move(NewVersions, Versions, false));
            }

            foreach (var folder in list.NewFolders)
                InPack(folder, () => Directory.CreateDirectory(Path.Combine(GameFolder, folder)));

            foreach (var change in list.Changes.Where(c => c.NewSha1 is not null))
                InPack(change.Path, () => move(New(change), InGame(change), false));

            InPack(
                Pack.RecordFileName,
                () => move(NewRecord, Path.Combine(packFolder, Pack.RecordFileName), true));
        }

        /// <summary>Puts every file back. Can be repeated until it works.</summary>
        /// <exception cref="InstallFailedException">A file is in use, or something is in its place.</exception>
        public void Undo(FileSwapList list)
        {
            foreach (var change in list.Changes.Where(c => c.NewSha1 is not null))
            {
                // The hash makes sure that this never takes away anything but lunch's new file.
                if (!File.Exists(New(change)) && File.Exists(InGame(change)))
                {
                    InPack(change.Path, () =>
                    {
                        if (UpdatePlan.Hash(InGame(change)) == change.NewSha1)
                            move(InGame(change), New(change), false);
                    });
                }
            }

            foreach (var folder in list.NewFolders.Reverse().Select(f => Path.Combine(GameFolder, f)))
            {
                if (Directory.Exists(folder) && !Directory.EnumerateFileSystemEntries(folder).Any())
                    InPack(null, () => Directory.Delete(folder));
            }

            foreach (var change in list.Changes.Where(c => File.Exists(Old(c))))
                InPack(change.Path, () => move(Old(change), InGame(change), false));

            if (list.ReplacesVersions)
            {
                if (!Directory.Exists(NewVersions) && Directory.Exists(Versions))
                    InPack(Pack.VersionsFolderName, () => move(Versions, NewVersions, false));

                if (Directory.Exists(OldVersions))
                    InPack(Pack.VersionsFolderName, () => move(OldVersions, Versions, false));
            }

            // From here on there is nothing to put back. This has to come before anything else in
            // the folder is deleted.
            InPack(null, () => File.Delete(NewRecord));
        }

        /// <summary>Windows doesn't delete files that are marked as read-only.</summary>
        public void AllowDeleting()
        {
            foreach (var old in new[] { Path.Combine(Folder, OldFolderName), OldVersions }.Where(Directory.Exists))
            {
                foreach (var file in Directory.EnumerateFiles(old, "*", SearchOption.AllDirectories))
                    File.SetAttributes(file, FileAttributes.Normal);
            }
        }

        private string InGame(FileChange change) => Path.Combine(GameFolder, change.Path);

        private string New(FileChange change) => Path.Combine(Folder, Pack.GameFolderName, change.Path);

        private string Old(FileChange change) => Path.Combine(Folder, OldFolderName, change.Path);

        /// <summary>
        /// Virus scanners on Windows keep files busy for a moment, so this doesn't give up right away.
        /// </summary>
        private static void InPack(string? path, Action action)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    action();
                    return;
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    if (attempt == 20)
                    {
                        throw new InstallFailedException(
                            "One of the pack's files can't be changed. Close Minecraft and other programs that "
                                + $"use the pack's folder, and try again. Reason: {e.Message}",
                            path,
                            e);
                    }

                    Thread.Sleep(100);
                }
            }
        }
    }
}
