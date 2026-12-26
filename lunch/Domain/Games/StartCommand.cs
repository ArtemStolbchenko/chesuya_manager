using lunch.Models.Players;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace lunch.Models.Games
{
    /// <param name="ExitCode">0 if all went well.</param>
    /// <param name="LastLines">The end of what the program had to say.</param>
    internal sealed record ToolResult(int ExitCode, string LastLines);

    /// <summary>Exactly what lunch asks Windows to start.</summary>
    /// <param name="Folder">The folder the program runs in.</param>
    internal sealed partial record StartCommand(string Program, IReadOnlyList<string> Arguments, string Folder)
    {
        /// <summary>For packs that don't say how much memory they need.</summary>
        public const int UsualMemoryMb = 4096;

        private const int LastLinesKept = 15;

        private static readonly TimeSpan ToolLimit = TimeSpan.FromMinutes(20);

        // The files are always those for Windows, so this is too.
        private const string ClassPathSeparator = ";";

        // Java obeys these, and other programs set them for the whole PC. They could, for example,
        // replace the pack's memory setting.
        private static readonly string[] JavaVariables = ["JAVA_TOOL_OPTIONS", "JDK_JAVA_OPTIONS", "_JAVA_OPTIONS"];

        /// <param name="gameFolder">Where the game keeps its mods, worlds and settings.</param>
        /// <param name="username">Has to be valid.</param>
        /// <exception cref="GameFilesException">The game asks for something lunch doesn't know.</exception>
        public static StartCommand For(PreparedGame game, string gameFolder, int? memoryMb, string username)
        {
            var values = new Dictionary<string, string>
            {
                ["auth_player_name"] = username,
                ["auth_uuid"] = OfflinePlayer.IdOf(username).ToString("N"),

                // There is no account, and the game accepts anything here until it needs one.
                ["auth_access_token"] = "0",
                ["auth_xuid"] = "",
                ["clientid"] = "",
                ["user_type"] = "legacy",

                ["version_name"] = game.Version,
                ["version_type"] = game.Type,
                ["game_directory"] = gameFolder,
                ["assets_root"] = game.AssetsFolder,
                ["assets_index_name"] = game.AssetIndex,
                ["natives_directory"] = game.NativesFolder,
                ["library_directory"] = game.LibrariesFolder,
                ["classpath_separator"] = ClassPathSeparator,
                ["classpath"] = string.Join(ClassPathSeparator, game.ClassPath),
                ["launcher_name"] = "lunch",
                ["launcher_version"] = typeof(StartCommand).Assembly.GetName().Version!.ToString(),
            };

            string Fill(string argument) => Placeholder().Replace(argument, match =>
                values.TryGetValue(match.Groups[1].Value, out var value)
                    ? value
                    : throw new GameFilesException(
                        $"It asks for \"{match.Value}\", which this version of lunch doesn't know. Get a newer lunch "
                            + "and try again."));

            return new StartCommand(
                game.Java,
                [
                    $"-Xmx{memoryMb ?? UsualMemoryMb}M",
                    .. game.JavaArguments.Select(Fill),
                    game.MainClass,
                    .. game.GameArguments.Select(Fill),
                ],
                gameFolder);
        }

        /// <summary>
        /// Starts the program and waits until it stops. It keeps running if lunch is closed.
        /// Returns its exit code, which is 0 if all went well.
        /// </summary>
        /// <exception cref="System.ComponentModel.Win32Exception">It can't be started.</exception>
        public async Task<int> RunAsync()
        {
            using var process = Start(StartInfo());
            await process.WaitForExitAsync();
            return process.ExitCode;
        }

        /// <summary>
        /// Runs a program that only does some work, without a window, and waits until it stops. It is
        /// stopped if it takes much longer than it ever should.
        /// </summary>
        /// <exception cref="System.ComponentModel.Win32Exception">It can't be started.</exception>
        public async Task<ToolResult> RunHiddenAsync()
        {
            var start = StartInfo();
            start.CreateNoWindow = true;
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            var lines = new Queue<string>();

            void Remember(string? line)
            {
                if (string.IsNullOrWhiteSpace(line))
                    return;

                lock (lines)
                {
                    lines.Enqueue(line);

                    if (lines.Count > LastLinesKept)
                        lines.Dequeue();
                }
            }

            using var process = Start(start);
            process.OutputDataReceived += (_, e) => Remember(e.Data);
            process.ErrorDataReceived += (_, e) => Remember(e.Data);
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            using var limit = new CancellationTokenSource(ToolLimit);

            try
            {
                await process.WaitForExitAsync(limit.Token);
            }
            catch (OperationCanceledException)
            {
                process.Kill(entireProcessTree: true);
                await process.WaitForExitAsync();
                Remember($"It was stopped, because it took longer than {ToolLimit.TotalMinutes} minutes.");
            }

            lock (lines)
                return new ToolResult(process.ExitCode, string.Join('\n', lines));
        }

        private ProcessStartInfo StartInfo()
        {
            var start = new ProcessStartInfo(Program, Arguments) { WorkingDirectory = Folder };

            foreach (var name in JavaVariables)
                start.Environment.Remove(name);

            return start;
        }

        private static Process Start(ProcessStartInfo start) =>
            Process.Start(start) ?? throw new InvalidOperationException("No new program was started.");

        [GeneratedRegex(@"\$\{([^}]*)\}")]
        private static partial Regex Placeholder();
    }
}
