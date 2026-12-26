using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Tests.Downloading;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;

namespace lunch.Tests.Games
{
    /// <summary>A small made-up Minecraft, in the format of Mojang's files. Change it before <see cref="Publish"/>.</summary>
    internal sealed class FakeMinecraft
    {
        public const string Id = "1.20.1";

        private readonly FakePlaces places;

        public FakeMinecraft(FakePlaces places)
        {
            this.places = places;
            Loader = new FakeNeoForge(places);
            Version = new JsonObject
            {
                ["id"] = Id,
                ["type"] = "release",
                ["mainClass"] = "net.minecraft.client.main.Main",
                ["arguments"] = new JsonObject
                {
                    ["jvm"] = new JsonArray(
                        Argument(new JsonArray("-XstartOnFirstThread"), Rule("allow", "osx")),
                        Argument("-Donly.windows=yes", Rule("allow", "windows")),
                        "-Djava.library.path=${natives_directory}",
                        "-cp",
                        "${classpath}"),
                    ["game"] = new JsonArray(
                        "--username",
                        "${auth_player_name}",
                        "--gameDir",
                        "${game_directory}"),
                },
                ["javaVersion"] = new JsonObject { ["component"] = "java-test", ["majorVersion"] = 17 },
                ["downloads"] = new JsonObject
                {
                    ["client"] = File("client.jar", "the game"),
                    ["server"] = File("server.jar", "not needed"),
                    ["client_mappings"] = File("mappings.txt", "the names"),
                },
                ["libraries"] = new JsonArray(
                    Library("everywhere.jar"),
                    Library("windows.jar", Rule("allow", "windows")),
                    Library("linux.jar", Rule("allow", "linux")),
                    Library("not-osx.jar", Rule("allow"), Rule("disallow", "osx")),
                    Library("not-windows.jar", Rule("allow"), Rule("disallow", "windows")),
                    Library("x86.jar", Rule("allow", "windows", "x86"))),
            };
            Assets = new JsonObject
            {
                ["minecraft/sounds/a.ogg"] = Asset("a"),
                ["minecraft/sounds/same-as-a.ogg"] = Asset("a"),
                ["minecraft/lang/b.json"] = Asset("b"),
            };
            Java = new JsonObject
            {
                ["bin"] = new JsonObject { ["type"] = "directory" },
                ["bin/javaw.exe"] = JavaFile("javaw.exe"),
                ["lib/modules"] = JavaFile("modules"),
            };
        }

        public JsonObject Version { get; }

        /// <summary>A loader for it. Change it before <see cref="FakeNeoForge.Publish"/>.</summary>
        public FakeNeoForge Loader { get; }

        public JsonArray Libraries => Version["libraries"]!.AsArray();

        public JsonArray JavaArguments => Version["arguments"]!["jvm"]!.AsArray();

        public JsonArray GameArguments => Version["arguments"]!["game"]!.AsArray();

        public JsonObject Assets { get; }

        /// <summary>Java's files, by path.</summary>
        public JsonObject Java { get; }

        public string AssetIndexSha1 { get; private set; } = "";

        public string JavaSha1 => JavaLists["java-test"].Sha1;

        public Dictionary<string, LockedFile> JavaLists { get; } = [];

        /// <summary>Puts the lists online, and returns what a blueprint would have.</summary>
        public LockedVersion Publish()
        {
            var index = File("index.json", new JsonObject { ["objects"] = Assets.DeepClone() }.ToJsonString());
            index["id"] = "5";
            AssetIndexSha1 = (string)index["sha1"]!;
            Version["assetIndex"] = index;
            JavaLists["java-test"] = Lock("java.json", new JsonObject { ["files"] = Java.DeepClone() }.ToJsonString());
            return new LockedVersion(Id, Lock("version.json", Version.ToJsonString()));
        }

        public GameFiles Files(string lunchFolder, Downloads downloads, EventLog log) =>
            new(lunchFolder, downloads, log, [new NeoForge(Loader.RunAsync)], JavaLists);

        public JsonObject Library(string name, params JsonNode[] rules)
        {
            var artifact = File(name, "library " + name);
            artifact["path"] = "org/test/" + name;
            var library = new JsonObject
            {
                ["name"] = "org.test:" + name,
                ["downloads"] = new JsonObject { ["artifact"] = artifact },
            };

            if (rules.Length > 0)
                library["rules"] = new JsonArray(rules);

            return library;
        }

        public static JsonObject Argument(JsonNode value, params JsonNode[] rules) =>
            new() { ["rules"] = new JsonArray(rules), ["value"] = value };

        public static JsonObject Rule(string action, string? system = null, string? architecture = null)
        {
            var rule = new JsonObject { ["action"] = action };

            if (system is not null)
                rule["os"] = new JsonObject { ["name"] = system };

            if (architecture is not null)
                rule["os"]!["arch"] = architecture;

            return rule;
        }

        public JsonObject JavaFile(string name) => new()
        {
            ["type"] = "file",
            ["executable"] = false,
            ["downloads"] = new JsonObject
            {
                ["lzma"] = File(name + ".lzma", "packed"),
                ["raw"] = File(name, "java " + name),
            },
        };

        public static string Sha1(string text) => Convert.ToHexStringLower(SHA1.HashData(Encoding.UTF8.GetBytes(text)));

        private JsonObject Asset(string text)
        {
            var sha1 = Sha1(text);
            places.Files[$"{sha1[..2]}/{sha1}"] = text;
            return new JsonObject { ["hash"] = sha1, ["size"] = text.Length };
        }

        private JsonObject File(string name, string text) => new()
        {
            ["sha1"] = Lock(name, text).Sha1,
            ["size"] = text.Length,
            ["url"] = FakePlaces.At(name).Url.AbsoluteUri,
        };

        private LockedFile Lock(string name, string text)
        {
            places.Files[name] = text;
            return new LockedFile(Sha1(text), [FakePlaces.At(name)]);
        }
    }
}
