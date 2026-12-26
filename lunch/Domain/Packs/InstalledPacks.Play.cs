using lunch.Models.Games;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Packs
{
    /// <summary>Playing an installed pack.</summary>
    internal sealed partial class InstalledPacks
    {
        private const string StillRunning =
            "Its game is still running. Close it, or any program that has the game's log open, and try again.";

        /// <summary>
        /// Starts a pack and waits until the player closes the game. Uses only what is on this PC.
        /// If it can't be started or stops with an error, that is reported.
        /// </summary>
        /// <param name="username">Has to be valid.</param>
        /// <param name="evenIfDamaged">Starts it although mods are missing or damaged, but not without the game.</param>
        /// <returns>Why it wasn't started, if <see cref="RepairAsync"/> can solve that. Otherwise null.</returns>
        public Task<PackDamage?> PlayAsync(Pack pack, string username, bool evenIfDamaged = false) =>
            Task.Run(() => TryPlayAsync(pack.Folder, username, evenIfDamaged));

        private async Task<PackDamage?> TryPlayAsync(string folder, string username, bool evenIfDamaged)
        {
            var id = Path.GetFileName(folder);
            FileStream inUse;

            try
            {
                // Also keeps other lunch windows from updating the pack during the game.
                inUse = Lock(Path.Combine(folder, PackLockName));
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                eventLog.Problem(
                    "The pack wasn't started, because its folder can't be used. Check that it isn't being played or "
                        + $"changed in another lunch window, and try again. Reason: {e.Message}",
                    pack: id);
                return null;
            }

            using (inUse)
            {
                // Another window may have changed it since it was listed.
                if (!FinishUpdate(folder) || ReadRecord(folder) is not { Problem: null } pack)
                    return null;

                if (IsGameRunning(pack))
                {
                    eventLog.Problem($"{pack.Record.Name} wasn't started. {StillRunning}", pack: id);
                    return null;
                }

                var (command, damage) = await CommandForAsync(pack, username, evenIfDamaged);

                if (command is not null)
                    await RunAsync(pack, command);

                return damage;
            }
        }

        /// <summary>
        /// A game that was started before lunch was closed no longer holds the pack's lock. But
        /// every game keeps its own log open for as long as it runs.
        /// </summary>
        private static bool IsGameRunning(Pack pack)
        {
            // Virus scanners on Windows can keep a file busy for a moment too.
            for (var attempt = 1; ; attempt++)
            {
                try
                {
                    using var log = new FileStream(
                        GameLogOf(pack), FileMode.Open, FileAccess.Read, FileShare.None);
                    return false;
                }
                catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
                {
                    return false;
                }
                catch (IOException) when (attempt < 10)
                {
                    Thread.Sleep(100);
                }
                catch (IOException)
                {
                    return true;
                }
                catch (UnauthorizedAccessException)
                {
                    // That has another reason, and starting or updating finds out if it matters.
                    return false;
                }
            }
        }

        private static string GameLogOf(Pack pack) => Path.Combine(pack.GameFolder, "logs", "latest.log");

        /// <summary>No command if the pack can't be started, after reporting why.</summary>
        private async Task<(StartCommand? Command, PackDamage? Damage)> CommandForAsync(
            Pack pack, string username, bool evenIfDamaged)
        {
            var record = pack.Record;

            try
            {
                if (await FindDamageAsync(pack) is { } damage && !(evenIfDamaged && damage.CanPlayAnyway))
                {
                    ReportDamage(pack, damage);
                    return (null, damage);
                }

                var game = await gameFiles.FindAsync(
                    record.Minecraft.Version,
                    record.Minecraft.Sha1,
                    pack.VersionsFolder,
                    IdOf(record.Loader));
                Directory.CreateDirectory(game.NativesFolder);
                return (StartCommand.For(game, pack.GameFolder, record.MemoryMb, username), null);
            }
            catch (Exception e) when (e is GameFilesException or IOException or UnauthorizedAccessException)
            {
                eventLog.Problem(
                    $"{record.Name} wasn't started. {e.Message} If this keeps happening, move the pack's folder "
                        + "somewhere else, press Look again, and install it again. Its worlds stay in the folder you "
                        + "moved, under \"game\\saves\".",
                    pack: pack.Id,
                    file: pack.Folder);
                return (null, null);
            }
        }

        private async Task RunAsync(Pack pack, StartCommand command)
        {
            var name = pack.Record.Name;

            // The clock of the disk can be a little behind.
            var started = DateTime.UtcNow.AddSeconds(-2);
            int exitCode;

            try
            {
                var running = run(command);
                eventLog.Info($"{name} was started.", pack: pack.Id);
                exitCode = await running;
            }
            catch (Exception e) when (e is Win32Exception or InvalidOperationException)
            {
                eventLog.Problem(
                    $"{name} wasn't started, because Windows refused to start its Java. A virus scanner may be "
                        + $"blocking it. Reason: {e.Message}",
                    pack: pack.Id,
                    file: command.Program);
                return;
            }

            if (exitCode == 0)
            {
                eventLog.Info($"{name} was closed.", pack: pack.Id);
                return;
            }

            // An older log is about an earlier game, and would send the player the wrong way.
            var log = GameLogOf(pack);
            var hasLog = File.Exists(log) && File.GetLastWriteTimeUtc(log) >= started;
            eventLog.Problem(
                $"{name} stopped with an error (code {exitCode}). "
                    + (hasLog
                        ? "The game's own log says what happened. Look at its last lines, or send it to someone who "
                            + "helps."
                        : "It stopped before it wrote its own log. Restart the PC and try again. If that doesn't "
                            + "help, the pack may need more memory than this PC has free."),
                pack: pack.Id,
                file: hasLog ? log : pack.GameFolder);
        }
    }
}
