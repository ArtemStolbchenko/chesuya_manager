using System;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using lunch.Models.Events;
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
                desktop.MainWindow = new MainWindow
                {
                    DataContext = services.GetRequiredService<MainWindowViewModel>(),
                };

                // Saves the last events before lunch closes.
                desktop.Exit += (_, _) => services.Dispose();

                // Comes after the window, which shows every event from here on.
                services.GetRequiredService<EventLog>().Info("lunch was started.");
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}