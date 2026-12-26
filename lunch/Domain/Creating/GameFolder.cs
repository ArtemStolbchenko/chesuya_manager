using System;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace lunch.Models.Creating
{
    /// <summary>
    /// What a game folder says about itself. Only XMCL's folders do, so everything can be missing.
    /// </summary>
    /// <param name="NeoForge">Its version, without the one of Minecraft in front.</param>
    /// <param name="Problem">Why lunch can't play what is in this folder, or null.</param>
    internal sealed record GameFolder(
        string Path,
        string Name,
        string? Description = null,
        string? Minecraft = null,
        string? NeoForge = null,
        int? MemoryMb = null,
        string? Problem = null)
    {
        /// <summary>XMCL's file with the name and versions of an instance.</summary>
        public const string InstanceFileName = "instance.json";

        // What at least one of has to be there. A folder that a launcher keeps its instances in has none.
        private static readonly string[] Signs =
            [InstanceFileName, "mods", "config", "resourcepacks", "shaderpacks", "options.txt"];

        /// <summary>Reads it, and never changes anything.</summary>
        public static GameFolder Read(string path)
        {
            path = System.IO.Path.GetFullPath(path);
            var folder = new GameFolder(path, new DirectoryInfo(path).Name);

            if (!Signs.Any(sign => System.IO.Path.Exists(System.IO.Path.Combine(path, sign))))
            {
                return folder with
                {
                    Problem = $"\"{path}\" doesn't look like a game folder. Choose the folder that has \"mods\" "
                        + "and \"config\" in it.",
                };
            }

            try
            {
                using var stream = new FileStream(
                    System.IO.Path.Combine(path, InstanceFileName),
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite | FileShare.Delete);
                using var document = JsonDocument.Parse(stream);
                return folder.With(document.RootElement);
            }
            catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
            {
                return folder;
            }
            catch (Exception e)
                when (e is JsonException or InvalidOperationException or IOException or UnauthorizedAccessException)
            {
                // The versions can still be typed.
                return folder;
            }
        }

        private GameFolder With(JsonElement instance)
        {
            var runtime = Find(instance, "runtime");
            var minecraft = Text(runtime, "minecraft");
            var neoForge = Text(runtime, "neoForged");
            var other = new[] { "forge", "fabricLoader", "quiltLoader", "optifine", "labyMod" }
                .FirstOrDefault(loader => Text(runtime, loader) is not null);

            // XMCL only uses its limit if this is switched on. Otherwise it depends on the PC.
            var memory = Find(instance, "assignMemory") is { ValueKind: JsonValueKind.True }
                && Find(instance, "maxMemory") is { ValueKind: JsonValueKind.Number } limit
                && limit.TryGetInt32(out var megabytes)
                && megabytes > 0
                    ? megabytes
                    : (int?)null;

            return this with
            {
                Name = Text(instance, "name") ?? Name,
                Description = Text(instance, "description"),
                Minecraft = minecraft,
                NeoForge = neoForge is null ? null : WithoutMinecraft(neoForge, minecraft),
                MemoryMb = memory,
                Problem = other is null
                    ? null
                    : $"This game folder uses {other} {Text(runtime, other)}, and this version of lunch can only "
                        + "install NeoForge. Choose another folder.",
            };
        }

        /// <summary>NeoForge for 1.20.1 has versions such as 1.20.1-47.1.106, and people leave out the first part.</summary>
        public static string WithoutMinecraft(string loaderVersion, string? minecraft) =>
            minecraft is not null && loaderVersion.StartsWith(minecraft + "-", StringComparison.Ordinal)
                ? loaderVersion[(minecraft.Length + 1)..]
                : loaderVersion;

        private static JsonElement? Find(JsonElement? parent, string name) =>
            parent is { ValueKind: JsonValueKind.Object } value && value.TryGetProperty(name, out var found)
                ? found
                : null;

        private static string? Text(JsonElement? parent, string name) =>
            Find(parent, name) is { ValueKind: JsonValueKind.String } value && value.GetString()?.Trim() is { Length: > 0 } text
                ? text
                : null;
    }
}
