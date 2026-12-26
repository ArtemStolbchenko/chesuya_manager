using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using lunch.Models.Events;
using lunch.Models.Sources;
using lunch.Persistence;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.ViewModels
{
    /// <summary>The blueprints in the folder the player chose.</summary>
    internal partial class BlueprintListViewModel(
        IBlueprintSource source, Settings settings, EventLog eventLog) : ViewModelBase
    {
        private int latestListing;

        /// <summary>Null if the player hasn't chosen a folder yet.</summary>
        [ObservableProperty]
        private string? folder;

        [ObservableProperty]
        private IReadOnlyList<ListedBlueprint> blueprints = [];

        /// <summary>Why the list is empty, or null if it isn't.</summary>
        [ObservableProperty]
        private string? message;

        public async Task ChooseAsync(string chosenFolder)
        {
            await settings.ChangeAsync(s => s with { BlueprintFolder = chosenFolder });
            await ListAsync();
        }

        [RelayCommand]
        private Task LookAgain() => ListAsync();

        /// <summary>Lists what is in the chosen folder now.</summary>
        public async Task ListAsync()
        {
            // The player may choose another folder while a slow one is still being read.
            var listing = ++latestListing;

            var chosen = (await settings.ReadAsync()).BlueprintFolder;

            if (listing != latestListing)
                return;

            Folder = chosen;
            Blueprints = [];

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
            Blueprints = found;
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
    }
}
