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
        [NotifyPropertyChangedFor(nameof(CanUpdate), nameof(CanPlay), nameof(InstallingText), nameof(UpdateNote))]
        private Pack? pack;

        /// <summary>Also true while it is being updated or repaired.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanInstall), nameof(CanUpdate), nameof(CanPlay), nameof(CanRepair))]
        private bool isInstalling;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanUpdate), nameof(CanPlay), nameof(CanRepair))]
        private bool isPlaying;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(InstallingText))]
        private bool isRepairing;

        /// <summary>Why it wasn't started the last time, or null.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanPlay), nameof(CanRepair), nameof(PlayText), nameof(DamageNote))]
        private PackDamage? damage;

        /// <summary>Whether the blueprint changed since the pack was installed or updated.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanUpdate), nameof(UpdateNote))]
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

        /// <summary>What to know before pressing Update, or null if there is nothing special.</summary>
        public string? UpdateNote =>
            HasUpdate
            && Usable is { } usable
            && Pack is { Problem: null, Record: var record }
            && InstalledPacks.DescribeVersionChange(record, usable.Blueprint) is { } change
                ? $"The update goes {change}. Your worlds are copied to a safe place first."
                : null;

        public string? DamageNote => Damage switch
        {
            null => null,
            { CanPlayAnyway: true } => "Some mods or packs are missing or damaged. Repair brings back the same ones.",
            _ => "Some files of the game are missing or damaged. Repair brings back the same versions.",
        };

        public string PlayText => Damage is null ? "Play" : "Play anyway";

        public string InstallingText => Progress switch
        {
            { IsMinecraft: true } p => $"Getting Minecraft, {p.Finished} of {p.Total} files ready",
            { } p => $"{Doing}, {p.Finished} of {p.Total} files downloaded",
            null => $"{Doing}...",
        };

        public bool CanInstall => Usable is not null && Pack is null && !IsInstalling;

        public bool CanUpdate => Usable is not null && IsInstalled && HasUpdate && !IsInstalling && !IsPlaying;

        /// <summary>Also with an update waiting, because those are never forced.</summary>
        public bool CanPlay => IsInstalled && !IsInstalling && !IsPlaying && Damage is null or { CanPlayAnyway: true };

        public bool CanRepair => Damage is not null && !IsInstalling && !IsPlaying;

        private string Doing => this switch
        {
            { IsRepairing: true } => "Repairing",
            { IsInstalled: true } => "Updating",
            _ => "Installing",
        };
    }
}
