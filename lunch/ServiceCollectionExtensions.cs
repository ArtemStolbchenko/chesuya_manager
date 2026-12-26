using Avalonia.Threading;
using lunch.Models.Events;
using lunch.Models.Modpacks;
using lunch.Persistence.Files;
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
                //.AddFileServiceImplementations()
                .AddSingleton(_ => new EventLog(Path.Combine(LunchFolder, "events.jsonl")))
                .AddSingleton<RunOnUiThread>(action => Dispatcher.UIThread.Post(action))
                .AddSingleton<EventLogViewModel>()
                .AddTransient<MainWindowViewModel>()
                .AddSingleton<IFileUpdateQueue, TickingFileUpdateQueue>()
                .AddTransient<IModpackService, ModpackService>()
                .AddTransient<IModpackSourceService, ModpackSourceService>();
        }

        public static IServiceCollection AddFileServiceImplementations(this IServiceCollection services)
        {
            System.Reflection.Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(item => item.GetInterfaces()
            .Where(i => i.IsGenericType).Any(i => i.GetGenericTypeDefinition() == typeof(IFileBackedItemDictionary<>)) && !item.IsAbstract && !item.IsInterface)
            .ToList()
            .ForEach(assignedTypes =>
            {
                var serviceType = assignedTypes.GetInterfaces().First(i => i.GetGenericTypeDefinition() == typeof(IFileBackedItemDictionary<>));
                services.AddSingleton(serviceType, assignedTypes);
            });

            return services;
        }

    }
}
