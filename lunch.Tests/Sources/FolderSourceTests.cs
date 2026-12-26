using lunch.Models.Events;
using lunch.Models.Sources;
using lunch.Persistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Sources
{
    public sealed class FolderSourceTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string folder;
        private readonly EventLog log;
        private readonly Settings settings;
        private readonly FolderSource source;

        public FolderSourceTests()
        {
            folder = Directory.CreateDirectory(Path.Combine(root, "packs")).FullName;
            log = new EventLog(Path.Combine(root, "events.jsonl"));
            settings = new Settings(Path.Combine(root, "settings.json"), log);
            source = new FolderSource(settings);
        }

        public void Dispose()
        {
            settings.Dispose();
            log.Dispose();
            Directory.Delete(root, recursive: true);
        }

        [Fact]
        public void Works_without_internet() => Assert.False(source.NeedsInternet);

        [Fact]
        public async Task Broken_blueprints_are_listed_between_the_others()
        {
            Write("alpha", ValidJson("Alpha"));
            Write("Broken", "{");
            Directory.CreateDirectory(Path.Combine(folder, "blueprints", "empty"));
            Write("zeta", ValidJson("Zeta"));

            var found = await ListAsync(folder);

            Assert.Equal(["alpha", "Broken", "empty", "zeta"], found.Select(b => b.Id));
            var alpha = Assert.IsType<UsableBlueprint>(found[0]);
            Assert.Equal("Alpha", alpha.Blueprint.Name);
            Assert.Equal("About Alpha", alpha.Blueprint.Description);
            Assert.Equal(Path.Combine(folder, "blueprints", "alpha"), alpha.Folder);
            Assert.Contains("not valid JSON", Assert.IsType<BrokenBlueprint>(found[1]).Problem);
            Assert.Contains("blueprint.json is missing", Assert.IsType<BrokenBlueprint>(found[2]).Problem);
            Assert.IsType<UsableBlueprint>(found[3]);
        }

        [Fact]
        public async Task Files_next_to_the_blueprints_are_ignored()
        {
            Write("alpha", ValidJson("Alpha"));
            File.WriteAllText(Path.Combine(folder, "blueprints", "readme.txt"), "");

            Assert.Equal("alpha", Assert.Single(await ListAsync(folder)).Id);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Folder_without_blueprints_gives_an_empty_list(bool hasBlueprintsFolder)
        {
            if (hasBlueprintsFolder)
                Directory.CreateDirectory(Path.Combine(folder, "blueprints"));

            Assert.Empty(await ListAsync(folder));
        }

        [Fact]
        public async Task No_chosen_folder_gives_an_empty_list() => Assert.Empty((await source.ListAsync()).Blueprints);

        [Fact]
        public async Task Missing_folder_is_named_in_the_message()
        {
            var missing = Path.Combine(root, "gone");

            var refusal = await Assert.ThrowsAsync<SourceUnavailableException>(() => ListAsync(missing));

            Assert.Contains(missing, refusal.Message);
            Assert.Contains("can't be found", refusal.Message);
        }

        [Fact]
        public async Task Unreadable_folder_is_named_in_the_message()
        {
            // A link to itself can't be opened.
            var blueprints = Path.Combine(folder, "blueprints");

            try
            {
                Directory.CreateSymbolicLink(blueprints, blueprints);
            }
            catch (Exception e) when (OperatingSystem.IsWindows() && e is (IOException or UnauthorizedAccessException))
            {
                // Windows only allows this with extra rights. CI runs on Linux.
                return;
            }

            var refusal = await Assert.ThrowsAsync<SourceUnavailableException>(() => ListAsync(folder));

            Assert.Contains(folder, refusal.Message);
            Assert.Contains("can't be read", refusal.Message);
        }

        private async Task<IReadOnlyList<ListedBlueprint>> ListAsync(string chosen)
        {
            await settings.ChangeAsync(s => s with { BlueprintFolder = chosen });
            return (await source.ListAsync()).Blueprints;
        }

        private void Write(string id, string json) =>
            File.WriteAllText(
                Path.Combine(Directory.CreateDirectory(Path.Combine(folder, "blueprints", id)).FullName, "blueprint.json"),
                json);

        private static string ValidJson(string name) => $$"""
            {
              "formatVersion": 1,
              "name": "{{name}}",
              "description": "About {{name}}",
              "minecraft": {
                "version": "1.20.1",
                "sha1": "0123456789abcdef0123456789abcdef01234567",
                "from": [{ "url": "https://example.com/1.20.1.json" }]
              }
            }
            """;
    }
}
