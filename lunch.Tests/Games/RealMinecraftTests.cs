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
            var url = new Uri($"https://piston-meta.mojang.com/v1/packages/{VersionSha1}/1.20.1.json");

            await new GameFiles(root, downloads, log, []).PrepareAsync(
                new LockedVersion("1.20.1", new LockedFile(VersionSha1, [new WebPlace(url)])), folder);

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

        /// <summary>Every program for Windows starts with MZ.</summary>
        private static string ReadStart(string path)
        {
            using var stream = File.OpenRead(path);
            return $"{(char)stream.ReadByte()}{(char)stream.ReadByte()}";
        }
    }
}
