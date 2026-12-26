using CommunityToolkit.Mvvm.ComponentModel;
using lunch.Models.Players;
using lunch.Persistence;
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

        /// <summary>Fills in what lunch remembers from last time.</summary>
        public async Task LoadAsync()
        {
            var saved = await settings.ReadAsync();

            // The player may already have started typing.
            if (Username.Length == 0)
                Username = saved.Username ?? "";

            await Blueprints.ListAsync();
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
