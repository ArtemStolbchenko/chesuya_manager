using lunch.Languages;
using lunch.Models.Blueprints;
using lunch.Persistence;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace lunch.Models.Sources
{
    /// <summary>The blueprints in the folder the player chose.</summary>
    internal sealed class FolderSource(Settings settings) : IBlueprintSource
    {
        public const string BlueprintsFolderName = "blueprints";

        public bool NeedsInternet => false;

        public Task<SourceListing?> ListKnownAsync() => Task.FromResult<SourceListing?>(null);

        public async Task<SourceListing> ListAsync()
        {
            var folder = (await settings.ReadAsync().ConfigureAwait(false)).BlueprintFolder;

            // The folder may be on a slow drive or another PC.
            return new SourceListing(
                folder is null ? [] : await Task.Run(() => List(folder)).ConfigureAwait(false));
        }

        /// <summary>Every blueprint in a folder that is laid out like a source.</summary>
        /// <exception cref="SourceUnavailableException">The folder can't be read.</exception>
        internal static List<ListedBlueprint> List(string folder)
        {
            if (!Directory.Exists(folder))
            {
                throw new SourceUnavailableException(Texts.Now.FolderNotFound(folder));
            }

            try
            {
                return Directory.EnumerateDirectories(Path.Combine(folder, BlueprintsFolderName))
                    .Order(StringComparer.OrdinalIgnoreCase)
                    .Select(Read)
                    .ToList();
            }
            catch (DirectoryNotFoundException)
            {
                return [];
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                throw new SourceUnavailableException(Texts.Now.FolderNotRead(folder, e.Message), e);
            }
        }

        private static ListedBlueprint Read(string blueprintFolder)
        {
            try
            {
                return new UsableBlueprint(blueprintFolder, BlueprintReader.Read(blueprintFolder));
            }
            catch (InvalidBlueprintException e)
            {
                return new BrokenBlueprint(blueprintFolder, e.Message);
            }
        }
    }
}
