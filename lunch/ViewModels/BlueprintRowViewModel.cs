using CommunityToolkit.Mvvm.ComponentModel;
using lunch.Languages;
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
        [NotifyPropertyChangedFor(nameof(CanRepair), nameof(DamageNote))]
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
                ? Texts.Now.UpdateNote(change)
                : null;

        public string? DamageNote => (IsInstalled ? Damage : null) switch
        {
            null => null,
            { CanPlayAnyway: true } => Texts.Now.ModsDamaged,
            _ => Texts.Now.GameDamaged,
        };

        public string PlayText => Damage is null ? Texts.Now.Play : Texts.Now.PlayAnyway;

        public string InstallingText => (Progress, IsRepairing, IsInstalled) switch
        {
            ({ IsMinecraft: true } p, _, _) => Texts.Now.GettingMinecraft(p.Finished, p.Total),
            ({ } p, true, _) => Texts.Now.RepairingFiles(p.Finished, p.Total),
            ({ } p, _, true) => Texts.Now.UpdatingFiles(p.Finished, p.Total),
            ({ } p, _, _) => Texts.Now.InstallingFiles(p.Finished, p.Total),
            (null, true, _) => Texts.Now.Repairing,
            (null, _, true) => Texts.Now.Updating,
            _ => Texts.Now.Installing,
        };

        public bool CanInstall => Usable is not null && Pack is null && !IsInstalling;

        public bool CanUpdate => Usable is not null && IsInstalled && HasUpdate && !IsInstalling && !IsPlaying;

        /// <summary>Also with an update waiting, because those are never forced.</summary>
        public bool CanPlay => IsInstalled && !IsInstalling && !IsPlaying && Damage is null or { CanPlayAnyway: true };

        public bool CanRepair => IsInstalled && Damage is not null && !IsInstalling && !IsPlaying;
    }
}
