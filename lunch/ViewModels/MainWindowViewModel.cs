using CommunityToolkit.Mvvm.ComponentModel;
using lunch.Languages;
using lunch.Models.Players;
using lunch.Persistence;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace lunch.ViewModels
{
    internal partial class MainWindowViewModel : ViewModelBase
    {
        private readonly Settings settings;

        /// <summary>What is in the username field. It is saved as soon as it is valid.</summary>
        [ObservableProperty]
        private string username = "";

        /// <summary>Why the username in the field can't be used, or null if there is nothing to say.</summary>
        [ObservableProperty]
        private string? usernameProblem;

        private Texts selectedLanguage = Language.Current.Texts;

        /// <summary>Setting it changes the whole window at once, and is saved.</summary>
        public Texts SelectedLanguage
        {
            get => selectedLanguage;
            set
            {
                if (SetProperty(ref selectedLanguage, value))
                    ChangeLanguage();
            }
        }

        public IReadOnlyList<Texts> Languages => Language.All;

        public string StatusMessage { get; set; } = "Ready";
        public EventLogViewModel EventLog { get; }
        public BlueprintListViewModel Blueprints { get; }
        public NewBlueprintViewModel NewBlueprint { get; }

        public MainWindowViewModel(
            EventLogViewModel eventLog,
            BlueprintListViewModel blueprints,
            NewBlueprintViewModel newBlueprint,
            Settings settings)
        {
            NewBlueprint = newBlueprint;
            EventLog = eventLog;
            Blueprints = blueprints;
            this.settings = settings;
        }

        /// <summary>Starts with the language of last time. Call this before the window opens.</summary>
        public void UseLanguage(SettingsValues saved)
        {
            Language.Current.Texts = Language.Find(saved.Language);
            SetProperty(ref selectedLanguage, Language.Current.Texts, nameof(SelectedLanguage));
        }

        /// <summary>Fills in what lunch remembers from last time.</summary>
        public async Task LoadAsync()
        {
            var saved = await settings.ReadAsync();

            // The player may already have started typing.
            if (Username.Length == 0)
                Username = saved.Username ?? "";

            await Blueprints.ListAsync();
        }

        private void ChangeLanguage()
        {
            Language.Current.Texts = SelectedLanguage;

            if (UsernameProblem is not null)
                UsernameProblem = UsernameRules.WhyRefused(Username);

            EventLog.ShowLanguage();
            NewBlueprint.ShowLanguage();

            // Saves in the background, and reports to the event log if that fails.
            var code = SelectedLanguage.Code;
            _ = settings.ChangeAsync(s => s with { Language = code });

            // What is wrong with a blueprint or pack is found out again, in the new language.
            _ = Blueprints.ListAsync();
        }

        partial void OnUsernameChanged(string value)
        {
            UsernameProblem = UsernameRules.WhyRefused(value);
            Blueprints.Username = UsernameProblem is null ? value : null;

            // Saves in the background, and reports to the event log if that fails.
            if (UsernameProblem is null)
                _ = settings.ChangeAsync(s => s with { Username = value });
        }
    }
}
