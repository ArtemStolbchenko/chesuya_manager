using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using lunch.ViewModels;
using System.Threading.Tasks;

namespace lunch.Views
{
    public partial class NewBlueprintView : UserControl
    {
        public NewBlueprintView()
        {
            InitializeComponent();
        }

        // The folder picker belongs to the window, so the view model can't open it by itself.
        private async void OnChooseGameClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is NewBlueprintViewModel viewModel
                && await PickAsync(
                    "Choose the game folder, with \"mods\" and \"config\" in it",
                    await viewModel.FindGameFoldersAsync()) is { } path)
            {
                await viewModel.ChooseGameFolderAsync(path);
            }
        }

        private async void OnChooseSaveInClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is NewBlueprintViewModel viewModel
                && await PickAsync("Choose where to save the blueprint", viewModel.SaveIn) is { } path)
            {
                viewModel.ChooseSaveIn(path);
            }
        }

        /// <summary>Null if the player closed the picker.</summary>
        private async Task<string?> PickAsync(string title, string? startIn)
        {
            if (TopLevel.GetTopLevel(this) is not { } window)
                return null;

            var chosen = await window.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = title,
                SuggestedStartLocation = startIn is null
                    ? null
                    : await window.StorageProvider.TryGetFolderFromPathAsync(startIn),
            });

            // Only a folder on a drive or network has a path.
            return chosen.Count > 0 ? chosen[0].TryGetLocalPath() : null;
        }
    }
}
