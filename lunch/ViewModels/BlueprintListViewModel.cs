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
    /// <summary>The blueprints in the folder the player chose, and the packs on this PC.</summary>
    internal partial class BlueprintListViewModel(
        IBlueprintSource source, InstalledPacks packs, Settings settings, EventLog eventLog) : ViewModelBase
    {
        private int latestListing;
        private string? installingId;
        private InstallProgress? installProgress;
        private int finishedInstalls;
        private IReadOnlyList<Pack> installed = [];

        /// <summary>Null if the player hasn't chosen a folder yet.</summary>
        [ObservableProperty]
        private string? folder;

        /// <summary>First the blueprints, then the installed packs that have none in this folder.</summary>
        [ObservableProperty]
        private IReadOnlyList<BlueprintRowViewModel> blueprints = [];

        /// <summary>Why there are no blueprints, or null if there are.</summary>
        [ObservableProperty]
        private string? message;

        public async Task ChooseAsync(string chosenFolder)
        {
            await settings.ChangeAsync(s => s with { BlueprintFolder = chosenFolder });
            await ListAsync();
        }

        [RelayCommand]
        private Task LookAgain() => ListAsync();

        /// <summary>One at a time: all Install buttons are off until it is done.</summary>
        [RelayCommand]
        private async Task Install(BlueprintRowViewModel row)
        {
            if (!row.CanInstall)
                return;

            installingId = row.Id;
            row.IsInstalling = true;

            // Progress brings every report back to the UI thread.
            var pack = await packs.InstallAsync(row.Usable!, new Progress<InstallProgress>(ShowProgress));

            installingId = null;
            installProgress = null;
            finishedInstalls++;

            if (pack is not null)
                installed = [.. installed, pack];

            // The list may have been made again in the meantime.
            foreach (var current in Blueprints.Where(b => HasId(b, row.Id)))
            {
                current.IsInstalling = false;
                current.Progress = null;
                current.Pack = pack;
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

        /// <summary>Lists what is in the chosen folder now, and what is installed.</summary>
        public async Task ListAsync()
        {
            // The player may choose another folder while a slow one is still being read.
            var listing = ++latestListing;

            var chosen = (await settings.ReadAsync()).BlueprintFolder;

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

            // Installed packs don't have to wait for the folder, or need it at all.
            Folder = chosen;
            Blueprints = ToRows([]);

            if (chosen is null)
            {
                Message = "Choose the folder that your blueprints are in.";
                return;
            }

            Message = "Looking for blueprints...";

            try
            {
                var found = await source.ListAsync();

                if (listing == latestListing)
                    Show(found, chosen);
            }
            catch (SourceUnavailableException e)
            {
                if (listing != latestListing)
                    return;

                Message = e.Message;
                eventLog.Problem(e.Message);
            }
        }

        private void Show(IReadOnlyList<ListedBlueprint> found, string chosen)
        {
            Blueprints = ToRows(found);
            Message = null;

            if (found.Count == 0)
            {
                Message = $"There are no blueprints in \"{chosen}\". Choose a folder that has a folder named "
                    + $"\"{FolderSource.BlueprintsFolderName}\" in it, with one folder for each blueprint.";
                eventLog.Warning(Message);
            }

            foreach (var broken in found.OfType<BrokenBlueprint>())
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
                row.IsInstalling = true;
                row.Progress = installProgress;
            }

            return rows;
        }

        // Ids are folder names, and Windows ignores upper and lower case in those.
        private static bool HasId(BlueprintRowViewModel row, string? id) =>
            string.Equals(row.Id, id, StringComparison.OrdinalIgnoreCase);
    }
}
