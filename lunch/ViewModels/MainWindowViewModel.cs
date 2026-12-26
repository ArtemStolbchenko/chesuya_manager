using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using lunch.Models;
using lunch.Models.Data;
using lunch.Models.Players;
using lunch.Persistence;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;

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
        public ICommand PlayCommand { get; }
        public EventLogViewModel EventLog { get; }
        
        public MainWindowViewModel(EventLogViewModel eventLog, Settings settings)
        {
            EventLog = eventLog;
            this.settings = settings;
            PlayCommand = new RelayCommand(Play);
        }

        /// <summary>Fills in what lunch remembers from last time.</summary>
        public async Task LoadAsync()
        {
            var saved = await settings.ReadAsync();

            // The player may already have started typing.
            if (Username.Length == 0)
                Username = saved.Username ?? "";
        }

        partial void OnUsernameChanged(string value)
        {
            UsernameProblem = UsernameRules.WhyRefused(value);

            // Saves in the background, and reports to the event log if that fails.
            if (UsernameProblem is null)
                _ = settings.ChangeAsync(s => s with { Username = value });
        }

        private void Play()
        {
            System.Diagnostics.Debug.WriteLine("HAHAHA PLAUUUUU");
            //var service = new ModpackService();

            var prerequisites = new GithubPrerequisites()
            {
                LocalTargetPath = "E:\\Micrufts\\chesuya2",
                RepoUrl = "https://github.com/ArtemStolbchenko/chesuya.git"
            };

            //service.Find(prerequisites);
        }
    }
}
