using lunch.Models.Games;
using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Xunit;

namespace lunch.Tests.Games
{
    public class StartCommandTests
    {
        // As on a friend's PC, with a space in the path.
        private static readonly PreparedGame Game = new(
            "1.20.1",
            "release",
            @"C:\Users\Ann Lee\lunch\shared\java\abc\bin\javaw.exe",
            ["-Dnatives=${natives_directory}", "-Dfrom=${launcher_name}", "-cp", "${classpath}"],
            [@"C:\Users\Ann Lee\a.jar", @"C:\Users\Ann Lee\1.20.1.jar"],
            "net.minecraft.client.main.Main",
            [
                "--username", "${auth_player_name}", "--version", "${version_name}", "--gameDir", "${game_directory}",
                "--assetsDir", "${assets_root}", "--assetIndex", "${assets_index_name}", "--uuid", "${auth_uuid}",
                "--accessToken", "${auth_access_token}", "--clientId", "${clientid}", "--xuid", "${auth_xuid}",
                "--userType", "${user_type}", "--versionType", "${version_type}",
            ],
            @"C:\Users\Ann Lee\assets",
            "def",
            @"C:\Users\Ann Lee\natives",
            @"C:\Users\Ann Lee\libraries");

        [Fact]
        public void Everything_Minecraft_1_20_1_asks_for_is_filled_in()
        {
            var command = StartCommand.For(Game, @"C:\Users\Ann Lee\game", 6144, "Notch");

            Assert.Equal(Game.Java, command.Program);
            Assert.Equal(@"C:\Users\Ann Lee\game", command.Folder);
            Assert.Equal(
                [
                    "-Xmx6144M",
                    @"-Dnatives=C:\Users\Ann Lee\natives",
                    "-Dfrom=lunch",
                    "-cp", @"C:\Users\Ann Lee\a.jar;C:\Users\Ann Lee\1.20.1.jar",
                    "net.minecraft.client.main.Main",
                    "--username", "Notch",
                    "--version", "1.20.1",
                    "--gameDir", @"C:\Users\Ann Lee\game",
                    "--assetsDir", @"C:\Users\Ann Lee\assets",
                    "--assetIndex", "def",
                    "--uuid", "b50ad385829d3141a2167e7d7539ba7f",
                    "--accessToken", "0",
                    "--clientId", "",
                    "--xuid", "",
                    "--userType", "legacy",
                    "--versionType", "release",
                ],
                command.Arguments);
        }

        [Fact]
        public void Pack_that_does_not_say_how_much_memory_gets_the_usual_amount() =>
            Assert.Equal("-Xmx4096M", StartCommand.For(Game, "game", null, "Notch").Arguments[0]);

        [Fact]
        public void Unknown_placeholder_is_refused()
        {
            var game = Game with { GameArguments = ["--new", "${something_new}"] };

            var e = Assert.Throws<GameFilesException>(() => StartCommand.For(game, "game", null, "Notch"));

            Assert.Contains("\"${something_new}\"", e.Message);
        }

        [Fact]
        public async Task Exit_code_of_the_program_is_returned()
        {
            var here = Path.GetTempPath();

            Assert.Equal(0, await new StartCommand("dotnet", ["--version"], here).RunAsync());
            Assert.NotEqual(0, await new StartCommand("dotnet", ["no such file.dll"], here).RunAsync());
            await Assert.ThrowsAsync<Win32Exception>(
                () => new StartCommand(Path.Combine(here, "no-such-java.exe"), [], here).RunAsync());
        }
    }
}
