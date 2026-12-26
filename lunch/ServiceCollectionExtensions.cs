using Avalonia.Threading;
using lunch.Models.Events;
using lunch.Models.Modpacks;
using lunch.Persistence;
using lunch.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lunch
{
    internal static class ServiceCollectionExtensions
    {
        private static string LunchFolder => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "lunch");

        public static IServiceCollection AddServices(this IServiceCollection services)
        {

            return services
                .AddSingleton(_ => new EventLog(Path.Combine(LunchFolder, "events.jsonl")))
                .AddSingleton(provider => new Settings(
                    Path.Combine(LunchFolder, "settings.json"),
                    provider.GetRequiredService<EventLog>()))
                .AddSingleton<RunOnUiThread>(action => Dispatcher.UIThread.Post(action))
                .AddSingleton<EventLogViewModel>()
                .AddTransient<MainWindowViewModel>()
                .AddTransient<IModpackService, ModpackService>()
                .AddTransient<IModpackSourceService, ModpackSourceService>();
        }

    }
}
