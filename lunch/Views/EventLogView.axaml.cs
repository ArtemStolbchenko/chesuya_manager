using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using lunch.Languages;
using lunch.ViewModels;
using System;
using System.Threading.Tasks;

namespace lunch.Views
{
    public partial class EventLogView : UserControl
    {
        public EventLogView()
        {
            InitializeComponent();
        }

        // The clipboard belongs to the window, so the view model can't reach it by itself.
        private async void OnCopyClick(object? sender, RoutedEventArgs e)
        {
            if (DataContext is EventLogViewModel viewModel)
                await viewModel.CopyAsync(CopyToClipboardAsync);
        }

        private Task CopyToClipboardAsync(string text) =>
            TopLevel.GetTopLevel(this)?.Clipboard?.SetTextAsync(text)
                ?? throw new InvalidOperationException(Texts.Now.NoClipboard);
    }
}
