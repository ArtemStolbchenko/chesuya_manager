using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using lunch.Languages;
using lunch.ViewModels;

namespace lunch.Views
{
    public partial class BlueprintListView : UserControl
    {
        public BlueprintListView()
        {
            InitializeComponent();
        }

        // The folder picker belongs to the window, so the view model can't open it by itself.
        private async void OnChooseClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is not BlueprintListViewModel viewModel
                || TopLevel.GetTopLevel(this) is not { } window)
            {
                return;
            }

            var chosen = await window.StorageProvider.OpenFolderPickerAsync(
                new FolderPickerOpenOptions { Title = Texts.Now.ChooseBlueprintFolder });

            // Empty if the player closed the picker. Only a folder on a drive or network has a path.
            if (chosen.Count > 0 && chosen[0].TryGetLocalPath() is { } path)
                await viewModel.ChooseAsync(path);
        }
    }
}
