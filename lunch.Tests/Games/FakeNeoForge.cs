using lunch.Models.Blueprints;
using lunch.Models.Games;
using lunch.Tests.Downloading;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

namespace lunch.Tests.Games
{
    /// <summary>
    /// A small made-up NeoForge installer, in the format of the real one for 1.20.1, and the tools it
    /// uses. Change it before <see cref="Publish"/>.
    /// </summary>
    internal sealed class FakeNeoForge
    {
        public const string Version = "1.2.3";

        private const string Own = "net/neoforged/forge/1.20.1-1.2.3/forge-1.20.1-1.2.3";

        private readonly FakePlaces places;

        public FakeNeoForge(FakePlaces places)
        {
            this.places = places;
            Profile = new JsonObject
            {
                ["spec"] = 1,
                ["version"] = "1.20.1-forge-1.2.3",
                ["json"] = "/version.json",
                ["minecraft"] = "1.20.1",
                ["data"] = new JsonObject
                {
                    ["MOJMAPS"] = Data("[net.minecraft:client:1.20.1:mappings@txt]"),
                    ["MC_SRG"] = Data("[net.minecraft:client:1.20.1-42:srg]"),
                    ["PATCHED"] = Data("[net.neoforged:forge:1.20.1-1.2.3:client]"),
                    ["PATCHED_SHA"] = Data($"'{FakeMinecraft.Sha1(Patched)}'"),
                    ["BINPATCH"] = Data("/data/client.lzma"),
                },
                ["processors"] = new JsonArray(
                    Step("server-only", ["--task", "SERVER"], sides: ["server"]),
                    Step(
                        "tools",
                        ["--task", "DOWNLOAD_MOJMAPS", "--version", "1.20.1", "--side", "{SIDE}", "--output", "{MOJMAPS}"]),
                    Step(
                        "tools",
                        ["--task", "RENAME", "--left", "{MINECRAFT_JAR}", "--right", "{MOJMAPS}", "--output", "{MC_SRG}"],
                        sides: ["client"]),
                    Step(
                        "patcher",
                        ["--left", "{MC_SRG}", "--right", "{BINPATCH}", "--output", "{PATCHED}"],
                        outputs: new JsonObject { ["{PATCHED}"] = "{PATCHED_SHA}" })),
                ["libraries"] = new JsonArray(
                    Library("org/tools/tools/1/tools-1.jar", Program("org.tools.Main")),
                    Library("org/tools/patcher/1/patcher-1.jar", Program("org.tools.Patcher")),
                    Library("org/tools/helper/1/helper-1.jar", "helper"),
                    Packed($"{Own}-universal.jar", "the loader")),
            };
            Start = new JsonObject
            {
                ["id"] = "1.20.1-forge-1.2.3",
                ["mainClass"] = "cpw.mods.bootstraplauncher.BootstrapLauncher",
                ["arguments"] = new JsonObject
                {
                    ["jvm"] = new JsonArray(
                        "-DlibraryDirectory=${library_directory}",
                        "-p",
                        "${library_directory}/a.jar${classpath_separator}${library_directory}/b.jar"),
                    ["game"] = new JsonArray("--launchTarget", "forgeclient"),
                },
                ["libraries"] = new JsonArray(
                    Library("org/loader/boot/2/boot-2.jar", "boot"),
                    Packed($"{Own}-universal.jar", "the loader"),
                    Packed($"{Own}-client.jar", Patched, isPacked: false)),
            };
        }

        /// <summary>What the steps make of the made-up Minecraft.</summary>
        public const string Patched = "the game+the names+the patch";

        public JsonObject Profile { get; }

        public JsonObject Start { get; }

        public JsonArray Steps => Profile["processors"]!.AsArray();

        /// <summary>What was run so far.</summary>
        public List<StartCommand> Ran { get; } = [];

        /// <summary>What the tools do, given the text of --left and --right.</summary>
        public Func<string, string, string> Tool { get; set; } = (left, right) => $"{left}+{right}";

        public ToolResult Result { get; set; } = new(0, "");

        private Dictionary<string, byte[]> Entries { get; } = new() { ["data/client.lzma"] = Bytes("the patch") };

        /// <summary>Puts the installer online, and returns what a blueprint would have.</summary>
        public LoaderVersion Publish(string version = Version)
        {
            Entries["install_profile.json"] = Bytes(Profile.ToJsonString());
            Entries["version.json"] = Bytes(Start.ToJsonString());
            return new LoaderVersion("neoforge", version, Lock("installer.jar", Zip(Entries)));
        }

        /// <summary>Does what the real tools do, without Java.</summary>
        public Task<ToolResult> RunAsync(StartCommand command)
        {
            Ran.Add(command);

            string After(string name) => command.Arguments[command.Arguments.ToList().IndexOf(name) + 1];

            if (Result.ExitCode == 0)
                File.WriteAllText(After("--output"), Tool(File.ReadAllText(After("--left")), File.ReadAllText(After("--right"))));

            return Task.FromResult(Result);
        }

        public static JsonObject Step(
            string tool, string[] arguments, string[]? sides = null, JsonObject? outputs = null)
        {
            var step = new JsonObject
            {
                ["jar"] = $"org.tools:{tool}:1",
                ["classpath"] = new JsonArray("org.tools:helper:1"),
                ["args"] = new JsonArray([.. arguments.Select(a => (JsonNode)a)]),
            };

            if (sides is not null)
                step["sides"] = new JsonArray([.. sides.Select(s => (JsonNode)s)]);

            if (outputs is not null)
                step["outputs"] = outputs;

            return step;
        }

        public JsonObject Library(string path, string text) => Library(path, Bytes(text));

        private JsonObject Library(string path, byte[] content)
        {
            var file = Lock(Path.GetFileName(path), content);
            return Library(path, file.Sha1, ((WebPlace)file.From[0]).Url.AbsoluteUri);
        }

        private JsonObject Packed(string path, string text, bool isPacked = true)
        {
            if (isPacked)
                Entries[$"maven/{path}"] = Bytes(text);

            return Library(path, FakeMinecraft.Sha1(text), "");
        }

        private static JsonObject Library(string path, string sha1, string url) => new()
        {
            ["name"] = path,
            ["downloads"] = new JsonObject
            {
                ["artifact"] = new JsonObject { ["path"] = path, ["url"] = url, ["sha1"] = sha1 },
            },
        };

        private static JsonObject Data(string client) => new() { ["client"] = client, ["server"] = "'not used'" };

        private static byte[] Program(string mainClass) =>
            Zip(new() { ["META-INF/MANIFEST.MF"] = Bytes($"Manifest-Version: 1.0\r\nMain-Class: {mainClass[..5]}\r\n {mainClass[5..]}\r\n") });

        private LockedFile Lock(string name, byte[] content)
        {
            places.Answers[name] = () => new MemoryStream(content);
            return new LockedFile(Convert.ToHexStringLower(SHA1.HashData(content)), [FakePlaces.At(name)]);
        }

        private static byte[] Bytes(string text) => Encoding.UTF8.GetBytes(text);

        private static byte[] Zip(Dictionary<string, byte[]> entries)
        {
            using var memory = new MemoryStream();

            using (var zip = new ZipArchive(memory, ZipArchiveMode.Create))
            {
                foreach (var (name, content) in entries)
                {
                    using var stream = zip.CreateEntry(name).Open();
                    stream.Write(content);
                }
            }

            return memory.ToArray();
        }
    }
}
