using CommunityToolkit.Mvvm.ComponentModel;
using lunch.Models.Packs;
using lunch.Models.Sources;

namespace lunch.ViewModels
{
    /// <summary>
    /// One modpack in the list: a blueprint, the pack installed from it, or both. An installed
    /// pack stays in the list when its blueprint is gone.
    /// </summary>
    internal partial class BlueprintRowViewModel(string id, ListedBlueprint? listed) : ViewModelBase
    {
        /// <summary>Null if it isn't installed.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(Name), nameof(IsInstalled), nameof(CanInstall))]
        private Pack? pack;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanInstall))]
        private bool isInstalling;

        /// <summary>Null if nothing is being downloaded.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(InstallingText))]
        private InstallProgress? progress;

        public string Id => id;

        /// <summary>Null if the blueprint is broken or gone.</summary>
        public UsableBlueprint? Usable => listed as UsableBlueprint;

        public string Name => Usable?.Blueprint.Name ?? Pack?.Record.Name ?? id;

        public string? Description => Usable?.Blueprint.Description;

        /// <summary>Why the blueprint can't be used, or null if there is nothing to say.</summary>
        public string? Problem => (listed as BrokenBlueprint)?.Problem;

        public bool IsInstalled => Pack is not null;

        public string InstallingText => Progress is { } p
            ? $"Installing, {p.Finished} of {p.Total} files downloaded"
            : "Installing...";

        public bool CanInstall => Usable is not null && !IsInstalled && !IsInstalling;
    }
}
