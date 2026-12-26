using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using lunch.Models.Events;
using lunch.Models.Packs;
using lunch.Models.Sources;
using lunch.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.ViewModels
{
    /// <summary>
    /// The blueprints from the git repo, or from a folder if the player chose one, and the packs
    /// on this PC.
    /// </summary>
    internal partial class BlueprintListViewModel(
        IBlueprintSource folderSource,
        IBlueprintSource repoSource,
        InstalledPacks packs,
        Settings settings,
        EventLog eventLog) : ViewModelBase
    {
        private int latestListing;
        private string? installingId;
        private bool isRepairing;
        private string? playingId;
        private InstallProgress? installProgress;
        private int finishedInstalls;
        private IReadOnlyList<Pack> installed = [];

        // What was found when Play was pressed, by the id of the pack.
        private readonly Dictionary<string, PackDamage> damages = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>Whether a pack is being installed, updated or repaired.</summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(InstallCommand), nameof(RepairCommand))]
        private bool isChanging;

        /// <summary>The folder the player chose. Null means that the blueprints come from the repo.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Place))]
        private string? folder;

        /// <summary>The address of the repo.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Place))]
        private string? repo;

        /// <summary>First the blueprints, then the installed packs that have none in this source.</summary>
        [ObservableProperty]
        private IReadOnlyList<BlueprintRowViewModel> blueprints = [];

        /// <summary>Why there are no blueprints, or null if there are.</summary>
        [ObservableProperty]
        private string? message;

        /// <summary>What there is to know about the shown blueprints, or null if nothing.</summary>
        [ObservableProperty]
        private string? note;

        /// <summary>The name to play with. Null while there is no valid one, and then Play is off.</summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(PlayCommand))]
        private string? username;

        /// <summary>Where the blueprints come from.</summary>
        public string? Place => Folder ?? Repo;

        public async Task ChooseAsync(string chosenFolder)
        {
            await settings.ChangeAsync(s => s with { BlueprintFolder = chosenFolder });
            await ListAsync();
        }

        [RelayCommand]
        private Task LookAgain() => ListAsync();

        /// <summary>Goes back from the chosen folder to the repo.</summary>
        [RelayCommand]
        private async Task UseRepo()
        {
            await settings.ChangeAsync(s => s with { BlueprintFolder = null });
            await ListAsync();
        }

        /// <summary>
        /// Installs a blueprint, or updates the pack if it is installed already. One at a time: all
        /// Install, Update and Repair buttons are off until it is done.
        /// </summary>
        [RelayCommand(CanExecute = nameof(IsNotChanging))]
        private async Task Install(BlueprintRowViewModel row)
        {
            if (!row.CanInstall && !row.CanUpdate)
                return;

            var before = row.Pack;
            await ChangeAsync(row, async progress =>
            {
                var pack = before is not null
                    ? await packs.UpdateAsync(row.Usable!, progress)
                    : await packs.InstallAsync(row.Usable!, progress);

                // Playing finds out again if there is still something wrong.
                if (pack?.Record != before?.Record)
                    damages.Remove(row.Id);

                return pack;
            });
        }

        /// <summary>Brings back missing and damaged files, without changing any version.</summary>
        [RelayCommand(CanExecute = nameof(IsNotChanging))]
        private async Task Repair(BlueprintRowViewModel row)
        {
            if (!row.CanRepair)
                return;

            isRepairing = true;
            await ChangeAsync(row, async progress =>
            {
                var (pack, isWhole) = await packs.RepairAsync(row.Pack!, row.Usable, progress);

                if (isWhole)
                    damages.Remove(row.Id);

                isRepairing = false;
                return pack;
            });
        }

        private bool IsNotChanging() => !IsChanging;

        private async Task ChangeAsync(
            BlueprintRowViewModel row, Func<IProgress<InstallProgress>, Task<Pack?>> change)
        {
            IsChanging = true;
            installingId = row.Id;
            row.IsRepairing = isRepairing;
            row.IsInstalling = true;

            // Progress brings every report back to the UI thread.
            var pack = await change(new Progress<InstallProgress>(ShowProgress));

            installingId = null;
            installProgress = null;
            finishedInstalls++;

            installed = installed.Where(p => !HasId(row, p.Id)).ToList();

            if (pack is not null)
                installed = [.. installed, pack];

            // The list may have been made again in the meantime.
            foreach (var current in Blueprints.Where(b => HasId(b, row.Id)))
            {
                current.IsInstalling = false;
                current.IsRepairing = false;
                current.Progress = null;
                current.Pack = pack;
                current.Damage = damages.GetValueOrDefault(current.Id);
            }

            IsChanging = false;

            await FindUpdatesAsync();
        }

        /// <summary>One at a time: all Play buttons are off until the game is closed.</summary>
        [RelayCommand(CanExecute = nameof(HasUsername))]
        private async Task Play(BlueprintRowViewModel row)
        {
            if (!row.CanPlay || Username is not { } name)
                return;

            playingId = row.Id;
            row.IsPlaying = true;

            // Once the player knows about missing mods, the button says "Play anyway".
            if (await packs.PlayAsync(row.Pack!, name, evenIfDamaged: row.Damage is not null) is { } damage)
                damages[row.Id] = damage;

            playingId = null;

            // The list may have been made again in the meantime.
            foreach (var current in Blueprints)
            {
                current.IsPlaying = false;
                current.Damage = damages.GetValueOrDefault(current.Id);
            }
        }

        private bool HasUsername() => Username is not null;

        /// <summary>Compares the shown packs with their blueprints.</summary>
        private async Task FindUpdatesAsync()
        {
            foreach (var row in Blueprints)
            {
                if (row is not { Usable: { } blueprint, Pack: { } pack })
                    continue;

                var hasUpdate = await packs.HasUpdateAsync(blueprint, pack);

                // It may have been updated in the meantime.
                if (row.Pack == pack)
                    row.HasUpdate = hasUpdate;
            }
        }

        private void ShowProgress(InstallProgress progress)
        {
            // A late report must not end up in the next install.
            if (installingId is null)
                return;

            installProgress = progress;

            foreach (var row in Blueprints.Where(b => HasId(b, installingId)))
                row.Progress = progress;
        }

        /// <summary>
        /// Lists what is installed and what is in the source. What was in the repo last time is
        /// shown while lunch looks for changes.
        /// </summary>
        public async Task ListAsync()
        {
            // The player may choose another folder while a slow one is still being read.
            var listing = ++latestListing;

            var values = await settings.ReadAsync();

            if (listing != latestListing)
                return;

            // A pack that was installed while reading may be missing from the answer.
            IReadOnlyList<Pack> onDisk;
            int finishedBefore;

            do
            {
                finishedBefore = finishedInstalls;
                onDisk = await packs.ListAsync();
            }
            while (finishedBefore != finishedInstalls);

            if (listing != latestListing)
                return;

            installed = onDisk;

            // Installed packs don't have to wait for the source, or need it at all.
            Folder = values.BlueprintFolder;
            Repo = GitSource.AddressIn(values);
            Blueprints = ToRows([]);
            Message = "Looking for blueprints...";
            Note = null;

            var source = Folder is null ? repoSource : folderSource;

            try
            {
                var known = await source.ListKnownAsync();

                if (listing != latestListing)
                    return;

                if (known is { Blueprints.Count: > 0 })
                {
                    Blueprints = ToRows(known.Blueprints);
                    Message = null;
                    Note = "Looking for changes...";
                    await FindUpdatesAsync();
                }

                var found = await source.ListAsync();

                if (listing == latestListing)
                {
                    Show(found);
                    await FindUpdatesAsync();
                }
            }
            catch (SourceUnavailableException e)
            {
                if (listing != latestListing)
                    return;

                Blueprints = ToRows([]);
                Message = e.Message;
                Note = null;
                eventLog.Problem(e.Message);
            }
        }

        private void Show(SourceListing found)
        {
            Blueprints = ToRows(found.Blueprints);
            Message = null;
            Note = found.Note;

            if (found.Blueprints.Count == 0)
            {
                Message = Folder is null
                    ? $"There are no blueprints in {Repo} yet. They appear here once its owner adds a folder "
                        + $"named \"{FolderSource.BlueprintsFolderName}\", with one folder for each blueprint."
                    : $"There are no blueprints in \"{Folder}\". Choose a folder that has a folder named "
                        + $"\"{FolderSource.BlueprintsFolderName}\" in it, with one folder for each blueprint.";
                eventLog.Warning(Message);
            }

            foreach (var broken in found.Blueprints.OfType<BrokenBlueprint>())
                eventLog.Warning(broken.Problem, pack: broken.Id);
        }

        private List<BlueprintRowViewModel> ToRows(IReadOnlyList<ListedBlueprint> found)
        {
            var rows = found.Select(blueprint => new BlueprintRowViewModel(blueprint.Id, blueprint)).ToList();

            foreach (var pack in installed)
            {
                var row = rows.Find(r => HasId(r, pack.Id));

                if (row is null)
                    rows.Add(row = new BlueprintRowViewModel(pack.Id, null));

                row.Pack = pack;
            }

            foreach (var row in rows.Where(r => HasId(r, installingId)))
            {
                row.IsRepairing = isRepairing;
                row.IsInstalling = true;
                row.Progress = installProgress;
            }

            foreach (var row in rows)
            {
                row.IsPlaying = HasId(row, playingId);
                row.Damage = damages.GetValueOrDefault(row.Id);
            }

            return rows;
        }

        // Ids are folder names, and Windows ignores upper and lower case in those.
        private static bool HasId(BlueprintRowViewModel row, string? id) =>
            string.Equals(row.Id, id, StringComparison.OrdinalIgnoreCase);
    }
}
