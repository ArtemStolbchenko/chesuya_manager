using lunch.Models.Blueprints;
using lunch.Models.Downloading;
using lunch.Models.Events;
using lunch.Models.Games;
using lunch.Models.Packs;
using lunch.Models.Sources;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lunch.Tests.WeeklyCheck
{
    /// <summary>
    /// Tries every place of every file in a source's blueprints, and installs each blueprint, to find
    /// out what no longer works.
    /// </summary>
    /// <param name="folder">Gets everything that is downloaded and installed.</param>
    /// <param name="createGameFiles">Is given the folder for lunch's files.</param>
    internal sealed class BlueprintCheck(
        string folder,
        IPlaceHandler handler,
        DownloadLimits limits,
        Func<string, Downloads, EventLog, GameFiles> createGameFiles)
    {
        /// <returns>Whether everything works, and a summary in Markdown.</returns>
        public async Task<(bool Works, string Summary)> RunAsync(IBlueprintSource source)
        {
            IReadOnlyList<ListedBlueprint> blueprints;

            try
            {
                blueprints = (await source.ListAsync()).Blueprints;
            }
            catch (SourceUnavailableException e)
            {
                return (false, $"# The blueprints couldn't be checked\n\n{e.Message}\n");
            }

            if (blueprints.Count == 0)
                return (true, "# Nothing was checked\n\nThere are no blueprints yet.\n");

            // Starts empty and never looks for nearby files, so everything comes from the real servers.
            using var log = new EventLog(Path.Combine(folder, "events.jsonl"));
            var lunchFolder = Path.Combine(folder, "lunch");
            var downloads = new Downloads([handler], log, Path.Combine(lunchFolder, "downloads"), limits);
            var packs = new InstalledPacks(
                lunchFolder, log, downloads, createGameFiles(lunchFolder, downloads, log));
            var details = new StringBuilder();
            var total = 0;

            foreach (var listed in blueprints)
            {
                var problems = listed switch
                {
                    UsableBlueprint usable => await CheckAsync(usable, packs, log),
                    BrokenBlueprint broken => [broken.Problem],
                    _ => throw new InvalidOperationException($"Unknown kind of blueprint: {listed}"),
                };

                total += problems.Count;
                details.Append($"\n## {listed.Id}\n\n");

                if (problems.Count == 0)
                    details.Append("Everything works.\n");

                // Indented, so that the lines of one problem stay together in the list.
                foreach (var problem in problems)
                    details.Append($"- {problem.ReplaceLineEndings("\n  ")}\n");
            }

            var title = total switch
            {
                0 => "Every blueprint works",
                1 => "1 problem in the blueprints",
                _ => $"{total} problems in the blueprints",
            };
            return (total == 0, $"# {title}\n{details}");
        }

        private async Task<List<string>> CheckAsync(UsableBlueprint listed, InstalledPacks packs, EventLog log)
        {
            var blueprint = listed.Blueprint;
            var problems = new List<string>();
            var minecraft = await TryPlacesAsync("Minecraft's version file", blueprint.Minecraft.File, problems);
            var loader = blueprint.Loader is null
                ? null
                : await TryPlacesAsync("The loader's installer", blueprint.Loader.File, problems);
            var downloads = new List<Download>();

            foreach (var download in blueprint.Downloads)
            {
                if (await TryPlacesAsync(download.Path, download.File, problems) is { } file)
                    downloads.Add(download with { File = file });
            }

            if (minecraft is null || (blueprint.Loader is not null && loader is null))
            {
                problems.Add("The install wasn't tried, because it can't start without the files above.");
                return problems;
            }

            // Only with what works. Otherwise the install would stop at the first dead link, and hide
            // problems with Minecraft's own files.
            var working = blueprint with
            {
                Minecraft = blueprint.Minecraft with { File = minecraft },
                Loader = loader is null ? null : blueprint.Loader! with { File = loader },
                Downloads = downloads,
            };
            var reported = new ConcurrentQueue<LogEvent>();
            log.Reported += reported.Enqueue;
            await packs.InstallAsync(listed with { Blueprint = working });
            log.Reported -= reported.Enqueue;
            problems.AddRange(reported.Where(e => e.Level != EventLevel.Info).Select(e => e.Message));
            return problems;
        }

        /// <summary>
        /// Downloads the file from each of its places. Returns it with only the places that work, or
        /// null if there are none.
        /// </summary>
        private async Task<LockedFile?> TryPlacesAsync(string name, LockedFile file, List<string> problems)
        {
            var working = new List<Place>();
            var failures = new List<string>();

            foreach (var place in file.From)
            {
                // A new folder each time, or a place could go on with what another one left.
                var attempt = Path.Combine(folder, "places", Guid.NewGuid().ToString("N"));
                using var log = new EventLog(Path.Combine(folder, "places.jsonl"));
                var downloads = new Downloads([handler], log, Path.Combine(attempt, "kept"), limits);

                try
                {
                    await downloads.FetchAsync(
                        new LockedFile(file.Sha1, [place]), Path.Combine(attempt, "file"), name);
                    working.Add(place);
                }
                catch (DownloadFailedException e)
                {
                    // The first line is advice for players. After it comes "- place: reason".
                    failures.Add(e.Message[(e.Message.IndexOf('\n') + 1)..]);
                }
                finally
                {
                    if (Directory.Exists(attempt))
                        Directory.Delete(attempt, recursive: true);
                }
            }

            if (failures.Count > 0)
            {
                var outcome = working.Count > 0 ? "still works from another place" : "can't be downloaded anymore";
                problems.Add($"`{name}` {outcome}. These places failed:\n{string.Join('\n', failures)}");
            }

            return working.Count > 0 ? file with { From = working } : null;
        }
    }
}
