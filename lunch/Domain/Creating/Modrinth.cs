using lunch.Models.Blueprints;
using lunch.Models.Internet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace lunch.Models.Creating
{
    /// <summary>Asks Modrinth for files by their hash. It gets nothing but the hashes.</summary>
    internal sealed class Modrinth(Network network)
    {
        private const int HashesAtOnce = 100;

        private static readonly Uri Lookup = new("https://api.modrinth.com/v2/version_files");

        /// <summary>Where each file can be downloaded, by its hash. Files it doesn't know are left out.</summary>
        /// <exception cref="NetworkException">It can't be asked, or gave an answer lunch doesn't understand.</exception>
        public async Task<IReadOnlyDictionary<string, WebPlace>> FindAsync(IEnumerable<string> hashes)
        {
            var found = new Dictionary<string, WebPlace>();

            foreach (var some in hashes.Distinct().Chunk(HashesAtOnce))
            {
                var question = JsonSerializer.Serialize(new { hashes = some, algorithm = "sha1" });
                var answer = await network.ReadTextAsync(Lookup, question).ConfigureAwait(false);

                try
                {
                    using var document = JsonDocument.Parse(answer);

                    // One version of a project can have several files.
                    foreach (var file in new JsonFields(document.RootElement).AllObjects()
                        .SelectMany(version => version.Fields.RequiredList("files")))
                    {
                        var sha1 = file.RequiredObject("hashes").RequiredSha1("sha1");

                        if (some.Contains(sha1))
                            found[sha1] = new WebPlace(file.RequiredUrl("url"));
                    }
                }
                catch (Exception e) when (e is JsonException or FormatException or InvalidOperationException)
                {
                    throw new NetworkException(
                        $"It gave an answer that this version of lunch doesn't understand. {e.Message}", e, mayPass: false);
                }
            }

            return found;
        }
    }
}
