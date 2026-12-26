using lunch.Languages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace lunch.Models.Creating
{
    /// <summary>A file that may go into the blueprint.</summary>
    /// <param name="Path">Where it is in the game folder, with / between folders.</param>
    /// <param name="Source">The file itself, which is somewhere else if there is a link in the path.</param>
    internal sealed record FoundFile(string Path, FileInfo Source)
    {
        /// <summary>The kinds of files that mods and packs are shared as.</summary>
        public bool IsArchive => Source.Extension.ToLowerInvariant() is ".jar" or ".zip"
            || System.IO.Path.GetExtension(Path).ToLowerInvariant() is ".jar" or ".zip";
    }

    /// <summary>
    /// Lists what is in a game folder, and decides by name what never goes into a blueprint: what
    /// the player made or did, and what the game or a launcher makes again by itself.
    /// </summary>
    internal sealed class FolderScan
    {
        private static readonly Func<Texts, string> Worlds = texts => texts.WorldsAndBackups;
        private static readonly Func<Texts, string> Pictures = texts => texts.ScreenshotsAndRecordings;
        private static readonly Func<Texts, string> Logs = texts => texts.Logs;
        private static readonly Func<Texts, string> Game = texts => texts.MinecraftFiles;
        private static readonly Func<Texts, string> Cache = texts => texts.MadeAgain;
        private static readonly Func<Texts, string> Private = texts => texts.SaysWhoPlays;
        private static readonly Func<Texts, string> Launcher = texts => texts.OfTheLauncher;

        // By path inside the game folder. Everything in a folder goes with it.
        private static readonly Dictionary<string, Func<Texts, string>> LeftOutPaths =
            new(StringComparer.OrdinalIgnoreCase)
        {
            ["saves"] = Worlds,
            ["backups"] = Worlds,
            ["simplebackups"] = Worlds,
            ["ftbbackups"] = Worlds,
            ["ftbbackups2"] = Worlds,

            // XMCL can run a server from a game folder, and links or copies a world into it.
            ["server"] = Worlds,
            ["world-backup"] = Worlds,
            ["screenshots"] = Pictures,
            ["replay_recordings"] = Pictures,
            ["replay_videos"] = Pictures,
            ["logs"] = Logs,
            ["crash-reports"] = Logs,
            ["debug"] = Logs,
            ["versions"] = Game,
            ["libraries"] = Game,
            ["assets"] = Game,
            ["natives"] = Game,
            ["bin"] = Game,
            ["runtime"] = Game,
            ["jre"] = Game,
            [".cache"] = Cache,
            ["cache"] = Cache,
            ["cachedImages"] = Cache,
            ["downloads"] = Cache,
            ["server-resource-packs"] = Cache,
            ["dynamic-resource-pack-cache"] = Cache,
            [".mixin.out"] = Cache,
            [".fabric"] = Cache,
            ["mods/.connector"] = Cache,
            ["temp"] = Cache,
            ["tmp"] = Cache,
            ["webcache"] = Cache,
            ["webcache2"] = Cache,
            ["servers.dat"] = Private,
            ["servers.dat_old"] = Private,
            ["usercache.json"] = Private,
            ["usernamecache.json"] = Private,
            ["command_history.txt"] = Private,
            ["realms_persistence.json"] = Private,
            ["ops.json"] = Private,
            ["whitelist.json"] = Private,
            ["banned-ips.json"] = Private,
            ["banned-players.json"] = Private,
            ["essential"] = Private,

            // Simple Voice Chat remembers the names of everybody whose volume was changed.
            ["config/voicechat/username-cache.json"] = Private,
            ["config/voicechat/player-volumes.properties"] = Private,

            // SimpleLogin keeps the player's password in it.
            [".sl_password"] = Private,

            ["stats"] = Private,
            ["local"] = Private,
            ["journeymap/data"] = Private,
            ["xaero"] = Private,
            ["XaeroWaypoints"] = Private,
            ["XaeroWorldMap"] = Private,
            ["Distant_Horizons_server_data"] = Private,
            [".bobby"] = Private,
            [GameFolder.InstanceFileName] = Launcher,
            ["minecraftinstance.json"] = Launcher,
            ["mmc-pack.json"] = Launcher,
            ["instance.cfg"] = Launcher,
            ["launcher_profiles.json"] = Launcher,
            ["launcher_accounts.json"] = Private,
            ["launcher_accounts_microsoft_store.json"] = Private,
            ["launcher_msa_credentials.bin"] = Private,
            ["launcher_msa_credentials_microsoft_store.bin"] = Private,
        };

        private readonly List<FoundFile> files = [];
        private readonly List<(string Path, string Reason)> leftOut = [];
        private readonly List<(string Path, string Target)> links = [];

        private FolderScan()
        {
        }

        public IReadOnlyList<FoundFile> Files => files;

        /// <summary>Folders end in /.</summary>
        public IReadOnlyList<(string Path, string Reason)> LeftOut => leftOut;

        /// <summary>Folders that are really somewhere else, such as one that many instances share.</summary>
        public IReadOnlyList<(string Path, string Target)> Links => links;

        /// <exception cref="IOException">A folder can't be read.</exception>
        /// <exception cref="UnauthorizedAccessException">A folder can't be read.</exception>
        public static FolderScan Of(string gameFolder)
        {
            var scan = new FolderScan();
            scan.Add(new DirectoryInfo(gameFolder), "", [new DirectoryInfo(gameFolder).FullName]);
            return scan;
        }

        /// <param name="path">Ends in / unless empty.</param>
        /// <param name="parents">The real paths of this folder and those around it, to notice links in a circle.</param>
        private void Add(DirectoryInfo folder, string path, IReadOnlyList<string> parents)
        {
            foreach (var item in folder.GetFileSystemInfos().OrderBy(i => i.Name, StringComparer.OrdinalIgnoreCase))
            {
                var itemPath = path + item.Name;
                var shownPath = item is DirectoryInfo ? itemPath + "/" : itemPath;

                if (WhyLeftOut(itemPath, item) is { } reason)
                {
                    leftOut.Add((shownPath, reason));
                    continue;
                }

                // Only links have a target. Files that a cloud drive keeps online don't.
                var real = item.LinkTarget is null ? item : item.ResolveLinkTarget(returnFinalTarget: true);

                if (real is not { Exists: true })
                {
                    leftOut.Add((shownPath, Texts.Now.LinkToNothing));
                }
                else if (real is DirectoryInfo inner)
                {
                    if (parents.Contains(inner.FullName))
                    {
                        leftOut.Add((shownPath, Texts.Now.LinkInACircle));
                        continue;
                    }

                    if (item.LinkTarget is not null)
                        links.Add((shownPath, inner.FullName));

                    Add(inner, itemPath + "/", [.. parents, inner.FullName]);
                }
                else
                {
                    files.Add(new FoundFile(itemPath, (FileInfo)real));
                }
            }
        }

        private static string? WhyLeftOut(string path, FileSystemInfo item)
        {
            if (LeftOutPaths.TryGetValue(path, out var reason))
                return reason(Texts.Now);

            var name = item.Name.ToLowerInvariant();

            if (item is DirectoryInfo)
                return name is ".git" ? Cache(Texts.Now) : null;

            if (name.EndsWith(".log") || name.EndsWith(".log.gz") || name.StartsWith("hs_err_pid"))
                return Logs(Texts.Now);

            if (name.EndsWith(".disabled") && path.StartsWith("mods/", StringComparison.OrdinalIgnoreCase))
                return Texts.Now.ModSwitchedOff;

            // Git would obey it in the blueprint too, and leave files out without a word.
            if (name is ".gitignore" or ".gitattributes")
                return Texts.Now.OfGit;

            return name is "thumbs.db" or "desktop.ini" or ".ds_store" ? Texts.Now.OfTheSystem : null;
        }
    }
}
