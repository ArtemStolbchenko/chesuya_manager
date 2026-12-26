using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace lunch.Models.Blueprints
{
    /// <summary>Writes a blueprint.json that <see cref="BlueprintReader"/> can read.</summary>
    internal static class BlueprintWriter
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,

            // Only escapes what JSON needs, so that people can read names in any language.
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true,
        };

        /// <param name="blueprintFolder">Must exist already.</param>
        /// <exception cref="IOException">It can't be saved.</exception>
        /// <exception cref="System.UnauthorizedAccessException">It can't be saved.</exception>
        public static void Write(Blueprint blueprint, string blueprintFolder)
        {
            var (minecraft, loader) = (blueprint.Minecraft, blueprint.Loader);
            var json = new
            {
                FormatVersion = BlueprintReader.SupportedFormat,
                blueprint.Name,
                Description = blueprint.Description.Length > 0 ? blueprint.Description : null,
                Minecraft = new { minecraft.Version, minecraft.File.Sha1, From = PlacesOf(minecraft.File) },
                Loader = loader is null
                    ? null
                    : new { loader.Type, loader.Version, loader.File.Sha1, From = PlacesOf(loader.File) },
                Downloads = blueprint.Downloads
                    .Select(download => new { download.Path, download.File.Sha1, From = PlacesOf(download.File) }),
                blueprint.MemoryMb,
            };

            File.WriteAllText(
                Path.Combine(blueprintFolder, BlueprintReader.FileName),
                JsonSerializer.Serialize(json, JsonOptions) + "\n");
        }

        // Only a newer lunch would know what to write for another kind of place.
        private static IEnumerable<object> PlacesOf(LockedFile file) =>
            file.From.Cast<WebPlace>().Select(place => new { Url = place.Url.AbsoluteUri });
    }
}
