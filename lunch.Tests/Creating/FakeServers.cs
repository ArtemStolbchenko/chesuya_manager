using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Tests.Creating
{
    /// <summary>Answers like Mojang, NeoForge and Modrinth do, for one version of each.</summary>
    internal sealed class FakeServers : HttpMessageHandler
    {
        public const string MinecraftAddress = "https://piston-meta.mojang.com/v1/packages/abc/1.20.1.json";
        public const string InstallerAddress =
            "https://maven.neoforged.net/releases/net/neoforged/forge/1.20.1-47.1.106/forge-1.20.1-47.1.106-installer.jar";

        public static readonly string MinecraftSha1 = new('a', 40);
        public static readonly string InstallerSha1 = new('b', 40);

        /// <summary>The addresses of the files that Modrinth knows, by hash.</summary>
        public Dictionary<string, string> OnModrinth { get; } = [];

        public ConcurrentQueue<string> AskedModrinth { get; } = [];

        /// <summary>Replaces the answer of Modrinth.</summary>
        public Func<HttpResponseMessage>? Modrinth { get; set; }

        /// <summary>Lets Modrinth know a file, and returns its address.</summary>
        public string Publish(byte[] content, string name)
        {
            var address = $"https://cdn.modrinth.com/data/{name}";
            OnModrinth[Convert.ToHexStringLower(SHA1.HashData(content))] = address;
            return address;
        }

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            switch (request.RequestUri!.AbsoluteUri)
            {
                case "https://piston-meta.mojang.com/mc/game/version_manifest_v2.json":
                    return Text(new JsonObject
                    {
                        ["versions"] = new JsonArray(new JsonObject
                        {
                            ["id"] = "1.20.1",
                            ["url"] = MinecraftAddress,
                            ["sha1"] = MinecraftSha1,
                        }),
                    }.ToJsonString());

                case InstallerAddress + ".sha1":
                    return Text(InstallerSha1);

                case "https://api.modrinth.com/v2/version_files":
                    var question = JsonNode.Parse(await request.Content!.ReadAsStringAsync(cancellationToken))!;
                    var hashes = question["hashes"].Deserialize<string[]>()!;

                    foreach (var hash in hashes)
                        AskedModrinth.Enqueue(hash);

                    return Modrinth?.Invoke() ?? Text(AnswerFor(hashes).ToJsonString());

                default:
                    return new HttpResponseMessage(HttpStatusCode.NotFound);
            }
        }

        private JsonObject AnswerFor(string[] hashes)
        {
            var answer = new JsonObject();

            foreach (var hash in hashes.Where(OnModrinth.ContainsKey))
            {
                // Versions often have more files than the one that was asked for.
                answer[hash] = new JsonObject
                {
                    ["files"] = new JsonArray(
                        FileOf(new string('c', 40), "https://cdn.modrinth.com/data/sources.jar"),
                        FileOf(hash, OnModrinth[hash])),
                };
            }

            return answer;
        }

        private static JsonObject FileOf(string sha1, string url) =>
            new() { ["hashes"] = new JsonObject { ["sha1"] = sha1 }, ["url"] = url };

        private static HttpResponseMessage Text(string text) =>
            new() { Content = new StringContent(text, Encoding.UTF8) };
    }
}
