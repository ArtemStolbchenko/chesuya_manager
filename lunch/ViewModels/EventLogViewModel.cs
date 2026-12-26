using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using lunch.Models.Events;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.ViewModels
{
    /// <summary>Runs an action on the UI thread, without waiting for it.</summary>
    internal delegate void RunOnUiThread(Action action);

    /// <summary>The list of events, and the notice about warnings and problems.</summary>
    internal partial class EventLogViewModel : ViewModelBase
    {
        private readonly EventLog eventLog;
        private Task? earlierLoaded;

        /// <summary>The warning or problem shown in the window until the player looks at it.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNotice))]
        private LogEvent? notice;

        /// <summary>How many warnings and problems wait besides <see cref="Notice"/>.</summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(MoreNoticesText))]
        private int moreNotices;

        [ObservableProperty]
        private bool isOpen;

        [ObservableProperty]
        private LogEvent? selectedEvent;

        [ObservableProperty]
        private string copyLabel = "Copy all";

        public EventLogViewModel(EventLog eventLog, RunOnUiThread runOnUiThread)
        {
            this.eventLog = eventLog;
            eventLog.Reported += logEvent => runOnUiThread(() => Add(logEvent));
        }

        /// <summary>Newest first.</summary>
        public ObservableCollection<LogEvent> Events { get; } = [];

        public bool HasNotice => Notice is not null;

        public string? MoreNoticesText => MoreNotices > 0 ? $"and {MoreNotices} more" : null;

        /// <summary>Copies every event as text, oldest first.</summary>
        public async Task CopyAsync(Func<string, Task> copyToClipboard)
        {
            await LoadEarlierAsync();

            try
            {
                await copyToClipboard(string.Join(Environment.NewLine, Events.Reverse().Select(e => e.ToText())));
                CopyLabel = "Copied";
            }
            catch (Exception exception)
            {
                eventLog.Warning($"The event log couldn't be copied. Try again. Reason: {exception.Message}");
            }
        }

        [RelayCommand]
        private Task Open() => OpenAt(null);

        [RelayCommand]
        private Task ShowNotice() => OpenAt(Notice);

        [RelayCommand]
        private void Close() => IsOpen = false;

        [RelayCommand]
        private void DismissNotice()
        {
            Notice = null;
            MoreNotices = 0;
        }

        private async Task OpenAt(LogEvent? logEvent)
        {
            CopyLabel = "Copy all";
            IsOpen = true;
            SelectedEvent = logEvent;
            DismissNotice();

            await LoadEarlierAsync();
        }

        private Task LoadEarlierAsync() => earlierLoaded ??= AddEarlierAsync();

        private async Task AddEarlierAsync()
        {
            IReadOnlyList<LogEvent> earlier = await eventLog.ReadEarlierAsync();

            foreach (var logEvent in earlier.Reverse())
                Events.Add(logEvent);
        }

        private void Add(LogEvent logEvent)
        {
            Events.Insert(0, logEvent);
            CopyLabel = "Copy all";

            if (logEvent.Level == EventLevel.Info)
                return;

            if (Notice is not null)
                MoreNotices++;

            // A later warning must not hide a problem.
            if (Notice is null || logEvent.Level >= Notice.Level)
                Notice = logEvent;
        }
    }
}
