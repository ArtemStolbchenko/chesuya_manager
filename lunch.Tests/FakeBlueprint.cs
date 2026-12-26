using System.IO;

namespace lunch.Tests
{
    /// <summary>For tests that make a blueprint in code, and only need its folder to be there.</summary>
    internal static class FakeBlueprint
    {
        /// <summary>Makes the folder if needed, and returns it.</summary>
        public static string Folder(params string[] path)
        {
            var folder = Directory.CreateDirectory(Path.Combine(path)).FullName;
            File.WriteAllText(Path.Combine(folder, "blueprint.json"), "{}");
            return folder;
        }
    }
}
