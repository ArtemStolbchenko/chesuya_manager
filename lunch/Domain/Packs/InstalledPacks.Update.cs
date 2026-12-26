using lunch.Models.Blueprints;
using lunch.Models.Sources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace lunch.Models.Packs
{
    /// <summary>Updating an installed pack. <see cref="UpdatePlan"/> has the rules.</summary>
    internal sealed partial class InstalledPacks
    {
        // Held by the lunch window that is changing or playing the pack.
        private const string PackLockName = "update";

        /// <summary>
        /// Whether the blueprint changed since the pack was installed or last updated. False if that
        /// can't be found out, after reporting why.
        /// </summary>
        public Task<bool> HasUpdateAsync(UsableBlueprint listed, Pack pack) =>
            Task.Run(() => HasUpdate(listed, pack));

        /// <summary>
        /// Brings a pack up to date with its blueprint completely or not at all, and keeps what the
        /// player added or changed. If it fails, that is reported and the pack is as it was.
        /// </summary>
        /// <returns>
        /// The pack as it is now, updated or not. Null if it can't be used at the moment.
        /// </returns>
        /// <param name="progress">Told about the downloads, if the update needs any.</param>
        public Task<Pack?> UpdateAsync(UsableBlueprint listed, IProgress<InstallProgress>? progress = null) =>
            Task.Run(() => TryUpdateAsync(listed, progress));

        private bool HasUpdate(UsableBlueprint listed, Pack pack)
        {
            var blueprint = listed.Blueprint;
            var record = pack.Record;

            if (record.Name != blueprint.Name
                || record.MemoryMb != blueprint.MemoryMb
                || record.Minecraft != MinecraftOf(blueprint)
                || record.Loader != LoaderOf(blueprint))
            {
                return true;
            }

            try
            {
                var folder = Path.Combine(listed.Folder, BlueprintReader.FilesFolderName);
                var bundled = Directory.Exists(folder)
                    ? Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories)
                        .Select(f => new PackFile(
                            Path.GetRelativePath(folder, f).Replace('\\', '/'), UpdatePlan.Hash(f)))
                    : [];

                return UpdatePlan.AreDifferent(record.Files, [.. bundled, .. FilesOf(blueprint.Downloads)]);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                eventLog.Warning(
                    $"lunch couldn't check if there is an update for {blueprint.Name}, because the blueprint's "
                        + $"files can't be read. Look again to retry. Reason: {e.Message}",
                    pack: pack.Id);
                return false;
            }
        }

        private async Task<Pack?> TryUpdateAsync(UsableBlueprint listed, IProgress<InstallProgress>? progress)
        {
            var name = listed.Blueprint.Name;
            var folder = Path.Combine(packsFolder, listed.Id);
            FileStream inUse;

            try
            {
                inUse = Lock(Path.Combine(folder, PackLockName));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                eventLog.Problem(
                    $"{name} wasn't updated, because its folder can't be used. Check that it isn't being played or "
                        + $"updated in another lunch window, and try again. Reason: {e.Message}",
                    pack: listed.Id);
                return Read(folder);
            }

            using (inUse)
            {
                if (!FinishUpdate(folder) || ReadRecord(folder) is not { } pack)
                    return null;

                string reason;
                string? file = null;

                try
                {
                    return await UpdateOrThrowAsync(listed, pack, progress);
                }
                catch (InstallFailedException e)
                {
                    (reason, file) = (e.Message, e.File);
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException)
                {
                    reason = $"{WriteAdvice} Reason: {e.Message}";
                }

                var isBack = FinishUpdate(folder, afterCrash: false);
                eventLog.Problem(
                    isBack
                        ? $"{name} wasn't updated, and is still as it was. {reason}"
                        : $"{name} wasn't updated. {reason}",
                    pack: listed.Id,
                    file: file);

                return isBack ? pack : null;
            }
        }

        private async Task<Pack> UpdateOrThrowAsync(
            UsableBlueprint listed, Pack pack, IProgress<InstallProgress>? progress)
        {
            var blueprint = listed.Blueprint;
            RejectNewVersions(pack.Record, blueprint);

            if (IsGameRunning(pack))
                throw new InstallFailedException(StillRunning);

            Directory.CreateDirectory(unfinishedFolder);
            var unfinished = Path.Combine(unfinishedFolder, Guid.NewGuid().ToString("N"));
            using var inUse = Lock(unfinished);

            try
            {
                var newFiles = Directory.CreateDirectory(Path.Combine(unfinished, Pack.GameFolderName)).FullName;
                var wanted = new List<PackFile>();
                CopyBundled(
                    new DirectoryInfo(Path.Combine(listed.Folder, BlueprintReader.FilesFolderName)),
                    newFiles,
                    "",
                    wanted);
                RejectFilesUsedAsFolders(blueprint.Downloads, wanted);
                wanted.AddRange(FilesOf(blueprint.Downloads));
                Save(FilesOf(blueprint.Downloads).ToList(), Path.Combine(unfinished, WantedFileName));

                var plan = await PlanAndDownloadAsync(pack, blueprint, wanted, newFiles, progress);
                RejectLinkedFolders(pack.GameFolder, plan.Changes);

                var record = pack.Record with
                {
                    Name = blueprint.Name,
                    MemoryMb = blueprint.MemoryMb,
                    Files = plan.Files,
                };
                var list = new FileSwapList(plan.Changes, NewFolders(pack.GameFolder, plan.Changes));
                Save(record, Path.Combine(unfinished, Pack.RecordFileName));
                Save(list, Path.Combine(unfinished, FileSwap.ListFileName));

                var swap = new FileSwap(pack.Folder, moveFile);
                swap.Do(unfinished, list);
                DeleteUpdateFolder(swap);
                Report(blueprint.Name, pack.Id, plan);
                return pack with { Record = record };
            }
            finally
            {
                // Both do nothing once the files are being swapped.
                KeepDownloads(unfinished);
                TryDelete(unfinished);
            }
        }

        /// <summary>
        /// Downloads only what the update needs. The player may change files during that, so the plan is made
        /// again afterwards.
        /// </summary>
        private async Task<UpdatePlan> PlanAndDownloadAsync(
            Pack pack,
            Blueprint blueprint,
            IReadOnlyList<PackFile> wanted,
            string newFiles,
            IProgress<InstallProgress>? progress)
        {
            while (true)
            {
                var plan = UpdatePlan.Make(pack.GameFolder, pack.Record.Files, wanted);
                var needed = plan.Changes.Where(c => c.NewSha1 is not null).Select(c => c.Path).ToHashSet();
                var missing = blueprint.Downloads
                    .Where(d => needed.Contains(d.Path) && !File.Exists(Path.Combine(newFiles, d.Path)))
                    .ToList();

                if (missing.Count == 0)
                    return plan;

                await DownloadAsync(missing, newFiles, pack.Id, progress);
            }
        }

        private static void RejectNewVersions(PackRecord record, Blueprint blueprint)
        {
            if (record.Minecraft == MinecraftOf(blueprint) && record.Loader == LoaderOf(blueprint))
                return;

            var before = Describe(record.Minecraft, record.Loader);
            var after = Describe(MinecraftOf(blueprint), LoaderOf(blueprint));

            throw new InstallFailedException(
                (before == after
                    ? $"The update needs a different file for {after}"
                    : $"The update changes the pack from {before} to {after}")
                    + ", and this version of lunch can't do that to an installed pack yet. You can keep playing "
                    + "the pack as it is.");

            static string Describe(PackVersion minecraft, PackLoader? loader) =>
                $"Minecraft {minecraft.Version} "
                    + (loader is null ? "without a loader" : $"with {loader.Type} {loader.Version}");
        }

        /// <summary>
        /// Players can replace a folder such as mods by a link, for example to the one of another
        /// launcher. lunch must not change files there.
        /// </summary>
        private static void RejectLinkedFolders(string gameFolder, IReadOnlyList<FileChange> changes)
        {
            var folders = changes.SelectMany(c => UpdatePlan.Folders(c.Path)).Distinct().Prepend("");

            foreach (var folder in folders)
            {
                if (new DirectoryInfo(Path.Combine(gameFolder, folder)).LinkTarget is { } target)
                {
                    throw new InstallFailedException(
                        $"One of the pack's folders is a link to \"{target}\", and lunch doesn't change files "
                            + "outside the pack. Replace the link by a normal folder and try again.",
                        folder);
                }
            }
        }

        private static List<string> NewFolders(string gameFolder, IReadOnlyList<FileChange> changes) =>
            changes
                .Where(c => c.NewSha1 is not null)
                .SelectMany(c => UpdatePlan.Folders(c.Path))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Where(f => !Directory.Exists(Path.Combine(gameFolder, f)))
                .ToList();

        /// <summary>
        /// Puts the pack back as it was if an update was cut off. Returns false if that isn't
        /// possible now, after reporting why. The pack must not be used then.
        /// </summary>
        private bool RecoverUpdate(string folder)
        {
            if (!Directory.Exists(new FileSwap(folder, moveFile).Folder))
                return true;

            try
            {
                using (Lock(Path.Combine(folder, PackLockName)))
                    return FinishUpdate(folder);
            }
            catch (IOException)
            {
                // The update is still running, and takes care of it.
                return true;
            }
            catch (UnauthorizedAccessException e)
            {
                ReportStuck(folder, null, e.Message);
                return false;
            }
        }

        /// <summary>Like <see cref="RecoverUpdate"/>, for when the pack is already locked.</summary>
        private bool FinishUpdate(string folder, bool afterCrash = true)
        {
            var swap = new FileSwap(folder, moveFile);

            if (!Directory.Exists(swap.Folder))
                return true;

            if (swap.IsUnfinished)
            {
                try
                {
                    var list = JsonSerializer.Deserialize<FileSwapList>(
                        File.ReadAllBytes(Path.Combine(swap.Folder, FileSwap.ListFileName)), JsonOptions);
                    swap.Undo(list ?? throw new JsonException("The list of changes is empty."));
                }
                catch (InstallFailedException e)
                {
                    ReportStuck(folder, e.File, e.Message);
                    return false;
                }
                catch (Exception e) when (e is JsonException or IOException or UnauthorizedAccessException)
                {
                    ReportStuck(folder, null, e.Message);
                    return false;
                }

                if (afterCrash)
                {
                    eventLog.Warning(
                        "The last update of this pack was cut off, so lunch put everything back as it was. You "
                            + "can update it again.",
                        pack: Path.GetFileName(folder));
                }

                KeepDownloads(swap.Folder);
            }

            DeleteUpdateFolder(swap);
            return true;
        }

        private void ReportStuck(string folder, string? file, string reason) =>
            eventLog.Problem(
                "An update of this pack stopped halfway, and lunch can't put its old files back yet. They are "
                    + "safe in the folder \"update\" in the pack's folder, so don't delete that. Solve the "
                    + $"reason below and press Look again. Reason: {reason}",
                pack: Path.GetFileName(folder),
                file: file);

        /// <summary>Only call this when the swap is done or undone.</summary>
        private void DeleteUpdateFolder(FileSwap swap)
        {
            Exception? failure;

            try
            {
                swap.AllowDeleting();
                failure = TryDelete(swap.Folder);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                failure = e;
            }

            if (failure is not null)
                WarnAboutLeftovers(swap.Folder, failure);
        }

        private void Report(string name, string id, UpdatePlan plan)
        {
            foreach (var (path, message) in plan.Warnings)
                eventLog.Warning(message, pack: id, file: path);

            var added = plan.Changes.Count(c => c.OldSha1 is null);
            var removed = plan.Changes.Count(c => c.NewSha1 is null);
            var replaced = plan.Changes.Count - added - removed;
            var kept = plan.KeptSettings switch
            {
                0 => "",
                1 => " One settings file that was changed on this PC was kept.",
                var count => $" {count} settings files that were changed on this PC were kept.",
            };

            eventLog.Info(
                $"{name} was updated. Files added: {added}, replaced: {replaced}, removed: {removed}.{kept}",
                pack: id);
        }

        private static IEnumerable<PackFile> FilesOf(IEnumerable<Download> downloads) =>
            downloads.Select(d => new PackFile(d.Path, d.File.Sha1));

        private static PackVersion MinecraftOf(Blueprint blueprint) =>
            new(blueprint.Minecraft.Version, blueprint.Minecraft.File.Sha1);

        private static PackLoader? LoaderOf(Blueprint blueprint) =>
            blueprint.Loader is { } loader ? new PackLoader(loader.Type, loader.Version, loader.File.Sha1) : null;
    }
}
