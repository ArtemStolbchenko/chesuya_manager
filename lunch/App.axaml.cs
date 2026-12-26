using lunch.Languages;
using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using lunch.Models.Events;
using lunch.Models.Packs;
using lunch.Persistence;
using lunch.ViewModels;
using lunch.Views;
using Microsoft.Extensions.DependencyInjection;

namespace lunch
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            var servicesCollection = new ServiceCollection();
            servicesCollection.AddServices();

            var services = servicesCollection.BuildServiceProvider();
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                var viewModel = services.GetRequiredService<MainWindowViewModel>();

                // The one file that is worth waiting for, so that the window never opens in another language.
                viewModel.UseLanguage(services.GetRequiredService<Settings>().ReadAsync().GetAwaiter().GetResult());
                desktop.MainWindow = new MainWindow
                {
                    DataContext = viewModel,
                };

                // Saves the last events and settings before lunch closes.
                desktop.Exit += (_, _) => services.Dispose();

                // Comes after the window, which shows every event from here on.
                services.GetRequiredService<EventLog>().Info(Texts.Now.LunchStarted);

                // Not waited for, so the window opens right away.
                _ = services.GetRequiredService<InstalledPacks>().CleanUpAsync();
                _ = viewModel.LoadAsync();
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}