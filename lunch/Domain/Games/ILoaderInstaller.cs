using lunch.Models.Blueprints;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <summary>
    /// Sets up one kind of loader. <see cref="GameFiles"/> gets the files, and this knows which ones
    /// are needed and what to do with them. Never uses the internet itself.
    /// </summary>
    internal interface ILoaderInstaller
    {
        /// <summary>The kind of loader, as blueprints write it.</summary>
        string Type { get; }

        /// <summary>Why this loader can't be installed for this Minecraft, or null if it can.</summary>
        string? WhyRefused(string minecraftVersion);

        /// <summary>The official address of the installer for one exact version of the loader.</summary>
        Uri InstallerAddress(string minecraftVersion, string loaderVersion);

        /// <summary>
        /// Reads what an installer needs and makes. Changes nothing, so it also tells what an
        /// installed pack should have.
        /// </summary>
        /// <exception cref="GameFilesException">It is damaged, for something else, or of a kind lunch doesn't know.</exception>
        LoaderPlan Read(LoaderFolders folders, string loaderVersion, VersionFile minecraft);

        /// <summary>Sets up the loader, after all files of the plan and Minecraft itself are there.</summary>
        /// <param name="java">The full path of the Java that Minecraft uses.</param>
        /// <param name="stepDone">Called after each of <see cref="LoaderPlan.Steps"/>.</param>
        /// <exception cref="GameFilesException">A step failed or made something else than it should.</exception>
        Task InstallAsync(LoaderPlan plan, string java, Action stepDone);
    }

    /// <summary>A file to fetch for the game.</summary>
    /// <param name="Target">The full path where it goes.</param>
    /// <param name="Name">What to call it in messages.</param>
    internal sealed record WantedFile(LockedFile File, string Target, string Name);

    /// <summary>All are full paths.</summary>
    /// <param name="Installer">The one file that the blueprint locks.</param>
    /// <param name="MinecraftJar">Mojang's, unchanged.</param>
    /// <param name="Libraries">The pack's own, for everything the loader runs with.</param>
    /// <param name="SharedLibraries">For the tools that are only needed to install it.</param>
    /// <param name="SharedMappings">For Mojang's lists of names, each named after its hash.</param>
    /// <param name="Work">For what can be thrown away afterwards.</param>
    internal sealed record LoaderFolders(
        string Installer,
        string MinecraftJar,
        string Libraries,
        string SharedLibraries,
        string SharedMappings,
        string Work)
    {
        /// <param name="path">With / between folders.</param>
        public static string At(string folder, string path) =>
            Path.Combine(folder, path.Replace('/', Path.DirectorySeparatorChar));
    }

    /// <param name="Downloads">What has to be fetched first.</param>
    /// <param name="Packed">What has to be taken out of the installer.</param>
    /// <param name="Made">The full paths of the files that the steps make and the game may need.</param>
    /// <param name="Libraries">
    /// The class path, as paths inside the folder for libraries. Goes before Minecraft's own.
    /// </param>
    /// <param name="JavaArguments">Goes after Minecraft's own, just like the other list.</param>
    internal sealed record LoaderPlan(
        LoaderFolders Folders,
        IReadOnlyList<WantedFile> Downloads,
        IReadOnlyList<PackedFile> Packed,
        IReadOnlyList<LoaderStep> Steps,
        IReadOnlyList<string> Made,
        IReadOnlyList<string> Libraries,
        string MainClass,
        IReadOnlyList<string> JavaArguments,
        IReadOnlyList<string> GameArguments);

    /// <summary>A file inside the installer.</summary>
    /// <param name="Sha1">Null if the installer doesn't say. Its own hash covers the file too.</param>
    internal sealed record PackedFile(string Entry, string Target, string? Sha1);

    /// <summary>A Java program that has to run once.</summary>
    /// <param name="Name">What to call it in messages.</param>
    /// <param name="Jar">Has the program. It is also the first of <paramref name="ClassPath"/>.</param>
    /// <param name="Outputs">The hash that each file must have afterwards, by full path.</param>
    internal sealed record LoaderStep(
        string Name,
        string Jar,
        IReadOnlyList<string> ClassPath,
        IReadOnlyList<string> Arguments,
        IReadOnlyDictionary<string, string> Outputs);
}
