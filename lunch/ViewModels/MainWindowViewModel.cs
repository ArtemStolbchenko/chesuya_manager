using CommunityToolkit.Mvvm.Input;
using lunch.Models;
using lunch.Models.Data;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace lunch.ViewModels
{
    internal partial class MainWindowViewModel : ViewModelBase
    {
        public string StatusMessage { get; set; } = "Ready";
        public ICommand PlayCommand { get; }
        public EventLogViewModel EventLog { get; }
        
        public MainWindowViewModel(EventLogViewModel eventLog)
        {
            EventLog = eventLog;
            PlayCommand = new RelayCommand(Play);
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
