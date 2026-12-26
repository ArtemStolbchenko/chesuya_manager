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
        [NotifyPropertyChangedFor(nameof(Name), nameof(Problem), nameof(IsInstalled), nameof(CanInstall))]
        [NotifyPropertyChangedFor(nameof(CanUpdate), nameof(CanPlay), nameof(InstallingText))]
        private Pack? pack;

        /// <summary>Also true while it is being updated.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanInstall), nameof(CanUpdate), nameof(CanPlay))]
        private bool isInstalling;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanUpdate), nameof(CanPlay))]
        private bool isPlaying;

        /// <summary>Whether the blueprint changed since the pack was installed or updated.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanUpdate))]
        private bool hasUpdate;

        /// <summary>Null if nothing is being downloaded.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(InstallingText))]
        private InstallProgress? progress;

        public string Id => id;

        /// <summary>Null if the blueprint is broken or gone.</summary>
        public UsableBlueprint? Usable => listed as UsableBlueprint;

        public string Name => Usable?.Blueprint.Name ?? Pack?.Record.Name ?? id;

        public string? Description => Usable?.Blueprint.Description;

        /// <summary>Why the pack or the blueprint can't be used, or null if there is nothing to say.</summary>
        public string? Problem => Pack?.Problem ?? (listed as BrokenBlueprint)?.Problem;

        /// <summary>False for a pack that is there, but can't be played.</summary>
        public bool IsInstalled => Pack is { Problem: null };

        public string InstallingText => Progress switch
        {
            { IsMinecraft: true } p => $"Getting Minecraft, {p.Finished} of {p.Total} files ready",
            { } p => $"{Doing}, {p.Finished} of {p.Total} files downloaded",
            null => $"{Doing}...",
        };

        public bool CanInstall => Usable is not null && Pack is null && !IsInstalling;

        public bool CanUpdate => Usable is not null && IsInstalled && HasUpdate && !IsInstalling && !IsPlaying;

        /// <summary>Also with an update waiting, because those are never forced.</summary>
        public bool CanPlay => IsInstalled && !IsInstalling && !IsPlaying;

        private string Doing => IsInstalled ? "Updating" : "Installing";
    }
}
