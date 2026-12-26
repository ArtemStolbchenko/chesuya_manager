using lunch.Languages;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Xunit;

namespace lunch.Tests.Languages
{
    public class TextsTests
    {
        private static readonly MethodInfo[] All = typeof(Texts)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Where(method => method.IsVirtual)
            .ToArray();

        public static TheoryData<string> Codes => [.. Language.All.Select(texts => texts.Code)];

        [Theory]
        [MemberData(nameof(Codes))]
        public void Nothing_is_left_in_another_language(string code)
        {
            var type = Find(code).GetType();
            var missing = All.Select(text => type.GetMethod(text.Name)!).Where(text => text.DeclaringType != type);

            Assert.Empty(missing.Select(text => text.Name));
        }

        [Theory]
        [MemberData(nameof(Codes))]
        public void Names_paths_and_numbers_are_in_every_language(string code)
        {
            var texts = Find(code);
            var forgotten =
                from text in All
                let arguments = text.GetParameters().Select(ExampleOf).ToArray()
                let expected = arguments.Select(a => a.ToString()!)
                let said = (string)text.Invoke(texts, arguments)!
                where string.IsNullOrWhiteSpace(said) || !expected.All(said.Contains)
                select $"{text.Name}: {said}";

            Assert.Empty(forgotten);
        }

        [Fact]
        public void Every_language_can_be_told_apart()
        {
            Assert.Distinct(Language.All.Select(texts => texts.Code));
            Assert.Distinct(Language.All.Select(texts => texts.LanguageName));
        }

        [Fact]
        public void New_players_start_in_Transcarpathian()
        {
            Assert.Equal("Гайда ся бавити", Language.Find(null).Play);
            Assert.Equal("лунчір", Language.Find("from-a-newer-lunch").AppName);
        }

        [Theory]
        [InlineData("uk", 1, "1 файл)")]
        [InlineData("uk", 3, "3 файли)")]
        [InlineData("uk", 5, "5 файлів)")]
        [InlineData("uk", 11, "11 файлів)")]
        [InlineData("uk", 12, "12 файлів)")]
        [InlineData("uk", 21, "21 файл)")]
        [InlineData("uk", 122, "122 файли)")]
        [InlineData("uk-fun", 3, "3 файлы)")]
        [InlineData("uk-fun", 5, "5 файлув)")]
        [InlineData("pl", 1, "1 plik)")]
        [InlineData("pl", 3, "3 pliki)")]
        [InlineData("pl", 5, "5 plików)")]
        [InlineData("pl", 12, "12 plików)")]
        [InlineData("pl", 21, "21 plików)")]
        [InlineData("pl", 22, "22 pliki)")]
        [InlineData("de", 1, "1 Datei)")]
        [InlineData("de", 2, "2 Dateien)")]
        public void Numbers_get_the_right_word(string code, int count, string end) =>
            Assert.EndsWith(end, Find(code).FolderWithFiles("mods/", count));

        /// <summary>
        /// Looks for English in the code, where no translation would ever reach it. Can't find everything, but
        /// does find the usual ways.
        /// </summary>
        [Fact]
        public void Windows_and_messages_take_their_words_from_Texts()
        {
            // Mistakes in the code itself, which players never see.
            string[] allowed = ["Call {nameof(Use)} first."];
            var inWindows = new Regex("""\b(?:Text|Content|Title|PlaceholderText|ToolTip\.Tip|AutomationProperties\.Name)="([^"{]+)"|(?:FallbackValue|TargetNullValue)='([^']+)'""");
            var inCode = new Regex("""(?:\.(?:Info|Warning|Problem)|Exception|\bInvalid|\bMakeProgress)\(\s*\$?"((?:[^"\\]|\\.)* (?:[^"\\]|\\.)*)["]""");
            var lunch = Path.Combine(Path.GetDirectoryName(ThisFile())!, "..", "..", "lunch");

            var found =
                from file in Directory.EnumerateFiles(lunch, "*", SearchOption.AllDirectories)
                let relative = Path.GetRelativePath(lunch, file).Replace('\\', '/')
                where !relative.StartsWith("bin/") && !relative.StartsWith("obj/")
                let pattern = relative.EndsWith(".axaml") ? inWindows : relative.EndsWith(".cs") ? inCode : null
                where pattern is not null
                from line in Uncommented(File.ReadAllText(file), pattern)
                where !allowed.Contains(line) && line is not ("Minecraft" or "NeoForge")
                select $"{relative}: {line}";

            Assert.Empty(found);
        }

        private static IEnumerable<string> Uncommented(string content, Regex pattern) =>
            pattern.Matches(Regex.Replace(content, @"^\s*///?.*$", "", RegexOptions.Multiline))
                .Select(match => match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value);

        private static Texts Find(string code) => Language.All.Single(texts => texts.Code == code);

        // More than one, because some texts say one without the number.
        private static object ExampleOf(ParameterInfo parameter, int position) => parameter.ParameterType switch
        {
            var type when type == typeof(string) => $"<{parameter.Name}>",
            var type => Convert.ChangeType(1002 + position, type),
        };

        private static string ThisFile([CallerFilePath] string path = "") => path;
    }
}
