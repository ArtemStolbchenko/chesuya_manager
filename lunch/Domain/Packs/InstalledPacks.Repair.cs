using lunch.Models.Blueprints;
using lunch.Models.Games;
using lunch.Models.Sources;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.Models.Packs
{
    /// <summary>Repairing an installed pack, and keeping its worlds safe when its Minecraft changes.</summary>
    internal sealed partial class InstalledPacks
    {
        private const int DamageShown = 5;

        /// <summary>
        /// Brings back missing and damaged files in exactly the versions the pack has, completely or not at
        /// all. Leaves everything of the player alone. If it fails, that is reported and the pack is as it was.
        /// </summary>
        /// <param name="listed">
        /// The pack's blueprint if there is one. It can have better places for the same files, but doesn't
        /// change what is installed.
        /// </param>
        /// <param name="progress">Told about the downloads, if the repair needs any.</param>
        /// <returns>
        /// The pack as it is now, or null if it can't be used at the moment. And whether it is whole again.
        /// </returns>
        public Task<(Pack? Pack, bool IsWhole)> RepairAsync(
            Pack pack, UsableBlueprint? listed, IProgress<InstallProgress>? progress = null) =>
            Task.Run(async () =>
            {
                var isWhole = false;
                var now = await TryChangeAsync(pack.Id, pack.Record.Name, "repaired", async current =>
                {
                    var repaired = await RepairOrThrowAsync(current, listed?.Blueprint, progress);
                    isWhole = true;
                    return repaired;
                });
                return (now, isWhole);
            });

        private async Task<Pack> RepairOrThrowAsync(
            Pack pack, Blueprint? blueprint, IProgress<InstallProgress>? progress)
        {
            var record = pack.Record;

            if (IsGameRunning(pack))
                throw new InstallFailedException(StillRunning);

            PackDamage? damage;

            try
            {
                damage = await FindDamageAsync(pack);
            }
            catch (GameFilesException e)
            {
                throw new InstallFailedException(e.Message, cause: e);
            }

            if (damage is null)
            {
                eventLog.Info($"{record.Name} has nothing to repair. All its files are there.", pack: pack.Id);
                return pack;
            }

            Directory.CreateDirectory(unfinishedFolder);
            var unfinished = Path.Combine(unfinishedFolder, Guid.NewGuid().ToString("N"));
            using var inUse = Lock(unfinished);

            try
            {
                var newFiles = Directory.CreateDirectory(Path.Combine(unfinished, Pack.GameFolderName)).FullName;
                RejectLinkedFolders(pack.GameFolder, damage.Mods);

                if (damage.Mods.Count > 0)
                {
                    var wanted = damage.Mods.Select(m => new Download(m.Path, Locked(m.NewSha1!))).ToList();
                    Save(FilesOf(wanted).ToList(), Path.Combine(unfinished, WantedFileName));
                    await DownloadAsync(wanted, newFiles, pack.Id, progress);
                }

                if (damage.Game.Count > 0)
                {
                    var (version, sha1) = record.Minecraft;
                    var java = await PrepareGameAsync(
                        new LockedVersion(version, Locked(sha1)),
                        record.Loader is { } loader
                            ? new LoaderVersion(loader.Type, loader.Version, Locked(loader.Sha1))
                            : null,
                        JavaOf(record),
                        Path.Combine(unfinished, Pack.VersionsFolderName),
                        pack.Id,
                        progress);
                    record = record with { Java = java.Sha1 };
                }

                var list = new FileSwapList(
                    damage.Mods, NewFolders(pack.GameFolder, damage.Mods), damage.Game.Count > 0);
                Save(record, Path.Combine(unfinished, Pack.RecordFileName));
                Save(list, Path.Combine(unfinished, FileSwap.ListFileName));

                var swap = new FileSwap(pack.Folder, moveFile);
                swap.Do(unfinished, list);
                DeleteUpdateFolder(swap);
                eventLog.Info(
                    $"{record.Name} was repaired, with the same versions as before. Files that were missing or "
                        + $"damaged: {damage.Game.Count + damage.Mods.Count}.",
                    pack: pack.Id);
                return pack with { Record = record };
            }
            finally
            {
                // Both do nothing once the files are being swapped.
                KeepDownloads(unfinished);
                TryDelete(unfinished);
            }

            LockedFile Locked(string sha1) => new(
                sha1,
                [
                    .. (blueprint is null ? [] : FilesIn(blueprint))
                        .Where(f => f.Sha1 == sha1)
                        .SelectMany(f => f.From)
                        .Concat(record.Places?.GetValueOrDefault(sha1) ?? [])
                        .Distinct(),
                ]);
        }

        /// <summary>Reads every file that lunch installed. Null if all is well.</summary>
        /// <exception cref="GameFilesException">Something is wrong that a repair can't solve.</exception>
        private async Task<PackDamage?> FindDamageAsync(Pack pack)
        {
            var record = pack.Record;

            // Its worlds were in there, so making a new one would only hide that they are gone.
            if (!Directory.Exists(pack.GameFolder))
                throw new GameFilesException($"Its game folder is missing: \"{pack.GameFolder}\".");

            var damage = new PackDamage(
                await gameFiles.CheckAsync(
                    record.Minecraft.Version,
                    record.Minecraft.Sha1,
                    pack.VersionsFolder,
                    IdOf(record.Loader),
                    record.Java),
                UpdatePlan.FindDamage(pack.GameFolder, record.Files));
            return damage is { Game.Count: 0, Mods.Count: 0 } ? null : damage;
        }

        private void ReportDamage(Pack pack, PackDamage damage)
        {
            var paths = damage.Game.Concat(damage.Mods.Select(m => m.Path)).ToList();
            var more = paths.Count > DamageShown ? $"\n- and {paths.Count - DamageShown} more" : "";
            eventLog.Problem(
                $"{pack.Record.Name} wasn't started, because some of its files are missing or damaged. Press Repair to "
                    + "bring back exactly the same ones. Your worlds, settings and own mods stay as they are."
                    + (damage.CanPlayAnyway ? " If you removed them on purpose, press Play anyway." : "")
                    + " What is missing or damaged:\n"
                    + string.Join('\n', paths.Take(DamageShown).Select(path => $"- {path}"))
                    + more,
                pack: pack.Id,
                file: paths[0]);
        }

        /// <summary>
        /// Copies all worlds into a new folder, which only gets its final name when it is complete.
        /// </summary>
        /// <returns>That folder, or null if there are no worlds.</returns>
        /// <exception cref="InstallFailedException">Not everything could be copied.</exception>
        private string? BackUpWorlds(Pack pack)
        {
            var worlds = new DirectoryInfo(Path.Combine(pack.GameFolder, "saves"));
            var unfinished = Path.Combine(pack.BackupsFolder, "unfinished");

            try
            {
                // A link to a drive that isn't connected doesn't exist either, but does have worlds.
                if (!worlds.Exists && worlds.LinkTarget is null && !File.Exists(worlds.FullName))
                    return null;

                if (worlds.GetFileSystemInfos().Length == 0)
                    return null;

                // Left when lunch was closed during an earlier copy.
                if (Directory.Exists(unfinished))
                    Directory.Delete(unfinished, recursive: true);

                CopyWorlds(worlds, Path.Combine(unfinished, worlds.Name));

                var finished = Path.Combine(
                    pack.BackupsFolder, $"{DateTime.Now:yyyy-MM-dd HH.mm.ss} Minecraft {pack.Record.Minecraft.Version}");
                MoveBackup(unfinished, finished);
                return finished;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                TryDelete(unfinished);
                throw new InstallFailedException(
                    "The update changes the version of Minecraft or its loader, and lunch couldn't make a copy of "
                        + "the worlds first. Check that the disk isn't full and that no other program is using the "
                        + $"worlds, and try again. Reason: {e.Message}",
                    worlds.FullName,
                    e);
            }
        }

        /// <summary>Follows links, because the worlds behind them change just the same.</summary>
        private void CopyWorlds(DirectoryInfo source, string target)
        {
            Directory.CreateDirectory(target);

            foreach (var item in source.GetFileSystemInfos())
            {
                var itemTarget = Path.Combine(target, item.Name);

                if (item is DirectoryInfo folder)
                {
                    CopyWorlds(folder, itemTarget);
                    continue;
                }

                // Fails if a program is still writing to it.
                using var input = new FileStream(item.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
                using var output = createFile(itemTarget);
                input.CopyTo(output);

                if (output is FileStream file)
                    file.Flush(flushToDisk: true);
            }
        }

        /// <summary>Virus scanners on Windows keep new files busy for a moment.</summary>
        private static void MoveBackup(string unfinished, string finished)
        {
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    Directory.Move(unfinished, finished);
                    return;
                }
                catch (Exception e) when (attempt < 20 && e is (IOException or UnauthorizedAccessException))
                {
                    System.Threading.Thread.Sleep(100);
                }
            }
        }

        /// <summary>Null for a pack that was installed before lunch remembered it.</summary>
        private static LockedFile? JavaOf(PackRecord record) =>
            record.Java is { } sha1 ? new LockedFile(sha1, record.Places?.GetValueOrDefault(sha1) ?? []) : null;

        private static (string Type, string Version, string Sha1)? IdOf(PackLoader? loader) =>
            loader is null ? null : (loader.Type, loader.Version, loader.Sha1);
    }
}
