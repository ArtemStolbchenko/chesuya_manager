using lunch.Models.Blueprints;
using lunch.Models.Sources;
using lunch.Tests.Downloading;
using lunch.Tests.Games;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.WeeklyCheck
{
    public sealed class BlueprintCheckTests : IDisposable
    {
        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly FakePlaces places = new();
        private readonly FakeMinecraft minecraft;
        private readonly FakeSource source = new();
        private LockedVersion version;
        private LoaderVersion loader;

        public BlueprintCheckTests()
        {
            minecraft = new FakeMinecraft(places);
            version = minecraft.Publish();
            loader = minecraft.Loader.Publish();
            places.Files["good"] = "abc";
            places.Files["also-good"] = "abc";
            places.Files["wrong"] = "something else";
        }

        public void Dispose() => Directory.Delete(root, recursive: true);

        [Fact]
        public async Task Working_blueprint_passes_after_trying_every_place()
        {
            Add("chesuya", Mod("mods/a.jar", FakePlaces.At("good"), FakePlaces.At("also-good")));

            var (works, summary) = await RunAsync();

            Assert.True(works, summary);
            Assert.Contains("## chesuya\n\nEverything works.", summary);
            Assert.Contains("also-good", places.Asked);
        }

        [Fact]
        public async Task Dead_wrong_and_unknown_places_are_reported_although_another_place_works()
        {
            Add("chesuya", Mod(
                "mods/a.jar",
                FakePlaces.At("good"),
                FakePlaces.At("dead"),
                FakePlaces.At("wrong"),
                new UnknownPlace("new-kind")));

            var (works, summary) = await RunAsync();

            Assert.False(works);
            Assert.StartsWith("# 1 problem in the blueprints\n", summary);
            Assert.Contains("- `mods/a.jar` still works from another place.", summary);
            Assert.Contains("\n  - https://test/dead: Server down.", summary);
            Assert.Contains("\n  - https://test/wrong: It gave a different file", summary);
            Assert.Contains("\n  - \"new-kind\": Skipped", summary);
            Assert.DoesNotContain("https://test/good", summary);
        }

        [Fact]
        public async Task Place_is_not_helped_by_what_another_one_left_behind()
        {
            // Everything arrives before the connection breaks, so the file is complete but failed.
            places.Answers["breaks"] = () => new BreakingStream("abc");
            Add("chesuya", Mod("mods/a.jar", FakePlaces.At("breaks"), FakePlaces.At("dead")));

            var (_, summary) = await RunAsync();

            Assert.Contains("https://test/dead: Server down.", summary);
        }

        [Fact]
        public async Task Dead_mod_does_not_hide_a_problem_with_Minecraft()
        {
            places.Files.Remove("everywhere.jar");
            Add("chesuya", Mod("mods/a.jar", FakePlaces.At("dead")));

            var (works, summary) = await RunAsync();

            Assert.False(works);
            Assert.StartsWith("# 2 problems in the blueprints\n", summary);
            Assert.Contains("- `mods/a.jar` can't be downloaded anymore.", summary);
            Assert.Contains("wasn't installed", summary);
            Assert.Contains("https://test/everywhere.jar", summary);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public async Task Dead_Minecraft_or_loader_is_reported(bool isLoader)
        {
            if (isLoader)
                loader = loader with { File = loader.File with { From = [FakePlaces.At("dead")] } };
            else
                version = version with { File = version.File with { From = [FakePlaces.At("dead")] } };

            Add("chesuya");

            var (works, summary) = await RunAsync();

            Assert.False(works);
            Assert.Contains("https://test/dead: Server down.", summary);
            Assert.Contains("The install wasn't tried", summary);
        }

        [Fact]
        public async Task Broken_blueprint_is_reported_and_the_others_are_still_checked()
        {
            source.Blueprints.Add(new BrokenBlueprint(Path.Combine(root, "broken"), "It has a typo."));
            Add("chesuya");

            var (works, summary) = await RunAsync();

            Assert.False(works);
            Assert.Contains("## broken\n\n- It has a typo.\n", summary);
            Assert.Contains("## chesuya\n\nEverything works.", summary);
        }

        [Fact]
        public async Task Source_without_blueprints_passes_but_says_that_nothing_was_checked()
        {
            var (works, summary) = await RunAsync();

            Assert.True(works);
            Assert.Contains("Nothing was checked", summary);
        }

        [Fact]
        public async Task Source_that_cannot_be_read_is_reported()
        {
            source.Failure = new SourceUnavailableException("The repo is gone.");

            var (works, summary) = await RunAsync();

            Assert.False(works);
            Assert.Contains("The repo is gone.", summary);
        }

        private Task<(bool Works, string Summary)> RunAsync() =>
            new BlueprintCheck(Path.Combine(root, "check"), places, FakePlaces.Quick, minecraft.Files).RunAsync(source);

        private void Add(string id, params Download[] downloads) => source.Blueprints.Add(new UsableBlueprint(
            FakeBlueprint.Folder(root, "source", id), new Blueprint(id, id, "", version, loader, downloads, null)));

        private static Download Mod(string path, params Place[] from) =>
            new(path, new LockedFile(FakeMinecraft.Sha1("abc"), from));

        private sealed class FakeSource : IBlueprintSource
        {
            public List<ListedBlueprint> Blueprints { get; } = [];

            public Exception? Failure { get; set; }

            public bool NeedsInternet => false;

            public Task<SourceListing?> ListKnownAsync() => Task.FromResult<SourceListing?>(null);

            public Task<SourceListing> ListAsync() => Failure is null
                ? Task.FromResult(new SourceListing(Blueprints.ToList()))
                : Task.FromException<SourceListing>(Failure);
        }

        private sealed class BreakingStream(string text) : MemoryStream(Encoding.UTF8.GetBytes(text))
        {
            public override async ValueTask<int> ReadAsync(
                Memory<byte> buffer, System.Threading.CancellationToken cancellationToken = default) =>
                await base.ReadAsync(buffer, cancellationToken) is > 0 and var count
                    ? count
                    : throw new IOException("Connection lost.");
        }
    }
}
