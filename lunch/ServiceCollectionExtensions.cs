using Avalonia.Threading;
using lunch.Models.Creating;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using lunch.Models.Packs;
using lunch.Models.Sources;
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
        private static readonly string LunchFolder = Persistence.LunchFolder.Choose(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            Persistence.LunchFolder.CodePage);

        public static IServiceCollection AddServices(this IServiceCollection services)
        {

            return services
                .AddSingleton(_ => new EventLog(Path.Combine(LunchFolder, "events.jsonl")))
                .AddSingleton(provider => new Settings(
                    Path.Combine(LunchFolder, "settings.json"),
                    provider.GetRequiredService<EventLog>()))
                .AddSingleton<RunOnUiThread>(action => Dispatcher.UIThread.Post(action))
                .AddSingleton<EventLogViewModel>()
                .AddSingleton<FolderSource>()
                .AddSingleton(provider => new GitSource(
                    Path.Combine(LunchFolder, "sources"),
                    provider.GetRequiredService<Settings>(),
                    provider.GetRequiredService<Network>(),
                    provider.GetRequiredService<EventLog>()))
                .AddSingleton(_ => new Network())
                .AddSingleton<IPlaceHandler, WebHandler>()
                .AddSingleton(provider => new NearbyFolders(
                    LunchFolder,
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    provider.GetRequiredService<Settings>()))
                .AddSingleton(provider => new NearbyFiles(
                    provider.GetRequiredService<NearbyFolders>(),
                    Path.Combine(LunchFolder, "nearby.json"),
                    provider.GetRequiredService<EventLog>()))
                .AddSingleton(provider => new Downloads(
                    provider.GetServices<IPlaceHandler>(),
                    provider.GetRequiredService<EventLog>(),
                    Path.Combine(LunchFolder, "downloads"),
                    nearby: provider.GetRequiredService<NearbyFiles>()))
                .AddSingleton<ILoaderInstaller>(_ => new NeoForge())
                .AddSingleton(provider => new GameFiles(
                    LunchFolder,
                    provider.GetRequiredService<Downloads>(),
                    provider.GetRequiredService<EventLog>(),
                    provider.GetServices<ILoaderInstaller>()))
                .AddSingleton(provider => new InstalledPacks(
                    LunchFolder,
                    provider.GetRequiredService<EventLog>(),
                    provider.GetRequiredService<Downloads>(),
                    provider.GetRequiredService<GameFiles>()))
                .AddSingleton(provider => new BlueprintListViewModel(
                    provider.GetRequiredService<FolderSource>(),
                    provider.GetRequiredService<GitSource>(),
                    provider.GetRequiredService<InstalledPacks>(),
                    provider.GetRequiredService<Settings>(),
                    provider.GetRequiredService<EventLog>()))
                .AddSingleton<Modrinth>()
                .AddSingleton<OfficialVersions>()
                .AddSingleton<BlueprintMaker>()
                .AddSingleton<NewBlueprintViewModel>()
                .AddTransient<MainWindowViewModel>();
        }

    }
}
