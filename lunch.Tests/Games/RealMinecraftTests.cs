using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Internet;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Games
{
    public sealed class RealMinecraftTests : IDisposable
    {
        private const string VersionSha1 = "7d22ec1fc932b4fcd0606ad7d076e47c31bb98c9";

        private static readonly LockedVersion Minecraft = new(
            "1.20.1",
            new LockedFile(
                VersionSha1,
                [new WebPlace(new Uri($"https://piston-meta.mojang.com/v1/packages/{VersionSha1}/1.20.1.json"))]));

        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;

        public void Dispose() => Directory.Delete(root, recursive: true);

        [RealServersFact]
        public async Task Minecraft_1_20_1_can_be_installed()
        {
            using var log = new EventLog(Path.Combine(root, "events.jsonl"));
            var reported = new ConcurrentQueue<LogEvent>();
            log.Reported += reported.Enqueue;
            using var network = new Network();
            var downloads = new Downloads([new WebHandler(network)], log, Path.Combine(root, "downloads"));
            var folder = Path.Combine(root, "unfinished", "versions");

            await new GameFiles(root, downloads, log, []).PrepareAsync(Minecraft, folder);

            Assert.Empty(reported);
            Assert.True(File.Exists(Path.Combine(folder, "1.20.1", "1.20.1.jar")));
            var java = Assert.Single(Directory.GetDirectories(Path.Combine(root, "shared", "java")));
            Assert.Equal("MZ", ReadStart(Path.Combine(java, "bin", "javaw.exe")));

            var libraries = Directory
                .EnumerateFiles(Path.Combine(root, "shared", "libraries"), "*.jar", SearchOption.AllDirectories)
                .Select(path => Path.GetFileName(path))
                .ToList();
            Assert.Contains("lwjgl-3.3.1-natives-windows.jar", libraries);
            Assert.DoesNotContain(libraries, name => name.Contains("linux") || name.Contains("macos"));
        }

        /// <summary>
        /// The game's files are for Windows. On another system, the steps of the installer use the Java
        /// of that system.
        /// </summary>
        [RealServersFact]
        public async Task NeoForge_for_1_20_1_can_be_installed()
        {
            const string version = "47.1.106";
            const string installer = $"net/neoforged/forge/1.20.1-{version}/forge-1.20.1-{version}-installer.jar";
            using var log = new EventLog(Path.Combine(root, "events.jsonl"));
            var reported = new ConcurrentQueue<LogEvent>();
            log.Reported += reported.Enqueue;
            using var network = new Network();
            var downloads = new Downloads([new WebHandler(network)], log, Path.Combine(root, "downloads"));
            var neoForge = OperatingSystem.IsWindows()
                ? new NeoForge()
                : new NeoForge(step => (step with { Program = "java" }).RunHiddenAsync());
            var folder = Path.Combine(root, "unfinished", "versions");
            var loader = new LoaderVersion(
                "neoforge",
                version,
                new LockedFile(
                    "0c6074dd66487388258e1bb5d2a962d52080a22c",
                    [new WebPlace(new Uri($"https://maven.neoforged.net/releases/{installer}"))]));
            var gameFiles = new GameFiles(root, downloads, log, [neoForge]);

            var java = await gameFiles.PrepareAsync(Minecraft, folder, loader);

            Assert.Empty(reported);
            Assert.Empty(await gameFiles.CheckAsync(
                Minecraft.Version, VersionSha1, folder, (loader.Type, version, loader.File.Sha1), java.Sha1));
            var game = await gameFiles.FindAsync(
                Minecraft.Version, VersionSha1, folder, (loader.Type, version, loader.File.Sha1));
            Assert.Equal("cpw.mods.bootstraplauncher.BootstrapLauncher", game.MainClass);
            Assert.All(game.ClassPath, path => Assert.True(File.Exists(path), path));

            // The loader looks for these itself, in the folder it is told.
            var own = Path.Combine(game.LibrariesFolder, "net", "neoforged", "forge", $"1.20.1-{version}");
            Assert.True(File.Exists(Path.Combine(own, $"forge-1.20.1-{version}-client.jar")));
            Assert.True(File.Exists(Path.Combine(own, $"forge-1.20.1-{version}-universal.jar")));
        }

        /// <summary>Every program for Windows starts with MZ.</summary>
        private static string ReadStart(string path)
        {
            using var stream = File.OpenRead(path);
            return $"{(char)stream.ReadByte()}{(char)stream.ReadByte()}";
        }
    }
}
