using LibGit2Sharp;
using System;
using System.IO;
using System.Linq;

namespace lunch.Models.Internet
{
    /// <summary>
    /// A copy of a git repo on this PC, without its files laid out. Only <see cref="Network"/>
    /// can fetch. Everything else works without internet.
    /// </summary>
    /// <param name="folder">Used for nothing else, and created by the first fetch.</param>
    internal sealed class GitCopy(string folder)
    {
        private const string RemoteName = "origin";
        private const string LatestName = "refs/lunch/latest";

        /// <summary>
        /// The newest commit of the repo's default branch as of the last fetch. Null if the repo
        /// was empty or nothing was fetched yet.
        /// </summary>
        /// <exception cref="GitCopyDamagedException"/>
        public string? Latest()
        {
            if (!Directory.Exists(folder))
                return null;

            try
            {
                using var repo = new Repository(folder);
                return repo.Refs[LatestName]?.TargetIdentifier;
            }
            catch (LibGit2SharpException e)
            {
                throw new GitCopyDamagedException(e);
            }
        }

        /// <summary>Writes the files of a commit to an empty folder, exactly as they are in the repo.</summary>
        /// <param name="index">
        /// A new file next to the target, which <see cref="IsUnchanged"/> needs later.
        /// </param>
        /// <exception cref="GitCopyDamagedException"/>
        /// <exception cref="IOException">The files can't be written.</exception>
        public void CheckOut(string commit, string target, string index)
        {
            Directory.CreateDirectory(target);

            try
            {
                using var repo = Open(target, index);
                repo.CheckoutPaths(commit, ["*"], new CheckoutOptions { CheckoutModifiers = CheckoutModifiers.Force });
            }
            catch (LibGit2SharpException e)
            {
                throw IsReadable() ? new IOException(e.Message, e) : new GitCopyDamagedException(e);
            }
        }

        /// <summary>Whether every file of <see cref="CheckOut"/> is still there and the same.</summary>
        /// <exception cref="GitCopyDamagedException"/>
        public bool IsUnchanged(string commit, string target, string index)
        {
            if (!Directory.Exists(target) || !File.Exists(index))
                return false;

            try
            {
                using var repo = Open(target, index);
                var tree = repo.Lookup<Commit>(commit)?.Tree ?? throw new GitCopyDamagedException();
                using var changes = repo.Diff.Compare<TreeChanges>(
                    tree, DiffTargets.Index | DiffTargets.WorkingDirectory);
                return changes.Count == 0;
            }
            catch (LibGit2SharpException e)
            {
                // Otherwise it is the index that is damaged.
                return IsReadable() ? false : throw new GitCopyDamagedException(e);
            }
        }

        /// <summary>Removes the copy, so that the next fetch gets everything again.</summary>
        public void Delete()
        {
            if (!Directory.Exists(folder))
                return;

            // Git makes its files read-only, and Windows doesn't delete those.
            foreach (var file in new DirectoryInfo(folder).EnumerateFiles("*", SearchOption.AllDirectories))
                file.IsReadOnly = false;

            Directory.Delete(folder, recursive: true);
        }

        /// <summary>
        /// Gets what is new since the last time. Blocks for as long as the server takes.
        /// Only for <see cref="Network"/>.
        /// </summary>
        /// <param name="goOn">Called when something arrives. False stops the fetch.</param>
        /// <exception cref="GitCopyDamagedException"/>
        /// <exception cref="NetworkException">The repo can't be reached.</exception>
        internal void Fetch(string address, Func<bool> goOn)
        {
            var askedForLogin = false;

            try
            {
                if (!Directory.Exists(folder))
                    Repository.Init(folder, isBare: true);

                using var repo = new Repository(folder);

                // The settings of git on this PC must not change what ends up in a pack.
                repo.Config.Set("core.autocrlf", false, ConfigurationLevel.Local);
                repo.Config.Set("core.eol", "lf", ConfigurationLevel.Local);
                repo.Config.Set("core.longpaths", true, ConfigurationLevel.Local);

                // Not with Remotes.Remove and Add, because that also forgets the latest commit.
                // Then everything would be fetched again.
                var refSpec = $"+HEAD:{LatestName}";
                repo.Config.Set($"remote.{RemoteName}.url", address, ConfigurationLevel.Local);
                repo.Config.Set($"remote.{RemoteName}.fetch", refSpec, ConfigurationLevel.Local);
                repo.Network.Fetch(
                    RemoteName,
                    [refSpec],
                    new FetchOptions
                    {
                        TagFetchMode = TagFetchMode.None,
                        OnProgress = _ => goOn(),
                        OnTransferProgress = _ => goOn(),
                        CredentialsProvider = (_, _, _) =>
                        {
                            askedForLogin = true;
                            throw new NotSupportedException("lunch never logs in.");
                        },
                    });
            }
            catch (Exception e) when (e is LibGit2SharpException or NotSupportedException)
            {
                // GitHub asks for a login instead of saying that a repo doesn't exist.
                if (askedForLogin)
                    throw new NetworkException("The repo doesn't exist, or not everyone may read it.", e, mayPass: false);

                if (!IsReadable())
                    throw new GitCopyDamagedException(e);

                throw new NetworkException($"The repo can't be reached. Reason: {e.Message.Trim().TrimEnd('.')}.", e);
            }
        }

        /// <summary>Reads everything that is needed to check out the latest commit and to fetch.</summary>
        private bool IsReadable()
        {
            try
            {
                using var repo = new Repository(folder);

                if (repo.Refs[LatestName] is not { } latest)
                    return true;

                _ = repo.Commits.QueryBy(new CommitFilter { IncludeReachableFrom = latest }).Count();
                return repo.Lookup<Commit>(latest.TargetIdentifier) is { } commit && IsReadable(commit.Tree);
            }
            catch (LibGit2SharpException)
            {
                return false;
            }
        }

        private static bool IsReadable(Tree tree) => tree.All(entry =>
        {
            switch (entry.TargetType)
            {
                case TreeEntryTargetType.Tree:
                    return entry.Target is Tree inner && IsReadable(inner);
                case TreeEntryTargetType.Blob when entry.Target is Blob blob:
                    // Git checks the hash when it opens a file.
                    blob.GetContentStream().Dispose();
                    return true;
                default:
                    // A link to another repo has no content here.
                    return entry.TargetType == TreeEntryTargetType.GitLink;
            }
        });

        private Repository Open(string target, string index) =>
            new(folder, new RepositoryOptions { WorkingDirectoryPath = target, IndexPath = index });
    }

    /// <summary>The copy can't be used anymore. <see cref="GitCopy.Delete"/> it and fetch again.</summary>
    internal sealed class GitCopyDamagedException(Exception? cause = null)
        : IOException($"The copy on this PC is damaged. {cause?.Message}".TrimEnd(), cause);
}
