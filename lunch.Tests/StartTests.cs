using lunch.Models.Events;
using lunch.Models.Packs;
using lunch.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests
{
    public sealed class StartTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;

        public void Dispose() => Directory.Delete(root, recursive: true);

        [Fact]
        public void Everything_that_lunch_starts_with_is_registered()
        {
            using var services = new ServiceCollection().AddServices().BuildServiceProvider(
                new ServiceProviderOptions { ValidateOnBuild = true, ValidateScopes = true });

            Assert.NotNull(services.GetRequiredService<MainWindowViewModel>());
            Assert.NotNull(services.GetRequiredService<InstalledPacks>());
        }

        [Fact]
        public async Task Crash_is_in_the_event_log_at_the_next_start()
        {
            var path = Path.Combine(root, "events.jsonl");

            App.ReportCrash(new EventLog(path), new InvalidOperationException("Something broke."));

            using var next = new EventLog(path);
            var crash = Assert.Single(await next.ReadEarlierAsync());
            Assert.Equal(EventLevel.Problem, crash.Level);
            Assert.Contains("InvalidOperationException: Something broke.", crash.Message);
        }
    }
}
