using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using lunch.Languages;
using lunch.Models.Creating;
using lunch.Models.Downloading;
using lunch.Models.Sources;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.ViewModels
{
    /// <summary>Asks what a blueprint needs, makes it from a game folder, and shows what ended up where.</summary>
    internal partial class NewBlueprintViewModel(
        BlueprintMaker maker, NearbyFolders nearby, BlueprintListViewModel blueprints) : ViewModelBase
    {
        [ObservableProperty]
        private bool isOpen;

        /// <summary>The game folder to make it from. Null until the player chose one.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Problem), nameof(FromText))]
        [NotifyCanExecuteChangedFor(nameof(MakeCommand))]
        private GameFolder? from;

        /// <summary>What players see.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Problem))]
        [NotifyCanExecuteChangedFor(nameof(MakeCommand))]
        private string name = "";

        /// <summary>The name of the blueprint's folder, which can't change later.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Problem))]
        [NotifyCanExecuteChangedFor(nameof(MakeCommand))]
        private string id = "";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Problem))]
        [NotifyCanExecuteChangedFor(nameof(MakeCommand))]
        private string minecraft = "";

        /// <summary>The version of NeoForge. Empty means vanilla.</summary>
        [ObservableProperty]
        private string neoForge = "";

        /// <summary>The folder that holds, or will hold, the folder "blueprints".</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Problem), nameof(SaveInText))]
        [NotifyCanExecuteChangedFor(nameof(MakeCommand))]
        private string? saveIn;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(ProgressText))]
        private MakeProgress? progress;

        /// <summary>Whether the last try failed. The event log says why.</summary>
        [ObservableProperty]
        private bool hasFailed;

        /// <summary>The result, or null while there is none.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsAsking))]
        private MadeBlueprint? made;

        /// <summary>Whether to show the questions, and not the result.</summary>
        public bool IsAsking => Made is null;

        public string FromText => From?.Path ?? Texts.Now.GameFolder;

        public string SaveInText => SaveIn ?? Texts.Now.SaveItIn;

        /// <summary>What is still missing or wrong, or null if it can be made.</summary>
        public string? Problem => this switch
        {
            { From: null } => Texts.Now.ChooseGameFolderFirst,
            { From.Problem: { } problem } => problem,
            _ when string.IsNullOrWhiteSpace(Name) => Texts.Now.TypeAName,
            _ when string.IsNullOrWhiteSpace(Id) => Texts.Now.TypeAFolderName,
            _ when string.IsNullOrWhiteSpace(Minecraft) => Texts.Now.TypeAVersion,
            { SaveIn: null } => Texts.Now.ChooseWhereToSaveIt,
            _ => null,
        };

        public string? ProgressText => Progress switch
        {
            null => null,
            { Total: 0 } => $"{Progress.What}...",
            _ => Texts.Now.Progress(Progress.What, Progress.Finished, Progress.Total),
        };

        /// <summary>Where to start looking for a game folder, or null if lunch doesn't know.</summary>
        public Task<string?> FindGameFoldersAsync() => Task.Run(nearby.FindXmclInstances);

        /// <summary>Fills in what the game folder knows about itself.</summary>
        public async Task ChooseGameFolderAsync(string folder)
        {
            var found = await Task.Run(() => GameFolder.Read(folder));
            From = found;
            Name = found.Name;
            Id = ToId(found.Name);
            Minecraft = found.Minecraft ?? "";
            NeoForge = found.NeoForge ?? "";
            HasFailed = false;
        }

        public void ChooseSaveIn(string folder)
        {
            // Easy to choose by mistake, and then lunch wouldn't find the blueprint.
            var chosen = new DirectoryInfo(folder);
            SaveIn = chosen.Name.Equals(FolderSource.BlueprintsFolderName, StringComparison.OrdinalIgnoreCase)
                && chosen.Parent is { } parent
                    ? parent.FullName
                    : folder;
        }

        /// <summary>Shows everything in the language that lunch speaks now.</summary>
        public void ShowLanguage()
        {
            // What is wrong with it was said in the other language, and it can't be used anyway.
            if (From?.Problem is not null)
                From = null;

            OnPropertyChanged(nameof(FromText));
            OnPropertyChanged(nameof(SaveInText));
            OnPropertyChanged(nameof(Problem));
            OnPropertyChanged(nameof(ProgressText));
        }

        [RelayCommand]
        private void Open()
        {
            Made = null;
            HasFailed = false;
            SaveIn ??= blueprints.Folder;
            IsOpen = true;
        }

        [RelayCommand]
        private void Close() => IsOpen = false;

        [RelayCommand(CanExecute = nameof(CanMake))]
        private async Task Make()
        {
            var loader = Models.Creating.GameFolder.WithoutMinecraft(NeoForge.Trim(), Minecraft.Trim());
            var wish = new BlueprintWish(
                From!, Id.Trim(), Name.Trim(), Minecraft.Trim(), loader.Length > 0 ? loader : null, SaveIn!);
            HasFailed = false;

            // Reports come back on the UI thread, and a late one must not stay.
            var reports = new Progress<MakeProgress>(report =>
            {
                if (MakeCommand.IsRunning)
                    Progress = report;
            });
            var result = await maker.MakeAsync(wish, reports);

            if (result is null)
            {
                HasFailed = true;
                Progress = null;
                return;
            }

            Made = result;
            Progress = null;

            // So that the author can install and try it before anyone else gets it.
            await blueprints.ChooseAsync(wish.SaveIn);
        }

        private bool CanMake() => Problem is null;

        /// <summary>Such as "my-pack-2" for "My Pack 2!".</summary>
        private static string ToId(string name)
        {
            var words = new string(name.ToLowerInvariant().Select(c => char.IsAsciiLetterOrDigit(c) ? c : ' ').ToArray());
            return string.Join('-', words.Split(' ', StringSplitOptions.RemoveEmptyEntries));
        }
    }
}
