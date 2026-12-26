using lunch.Models.Blueprints;
using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Xunit;

namespace lunch.Tests.Blueprints
{
    public sealed class BlueprintReaderTests : IDisposable
    {
        private const string ValidJson = """
            {
              "formatVersion": 1,
              "name": "Chesuya",
              "description": "Main pack",
              "minecraft": {
                "version": "1.20.1",
                "sha1": "0123456789abcdef0123456789abcdef01234567",
                "from": [{ "url": "https://example.com/1.20.1.json" }]
              },
              "loader": {
                "type": "neoforge",
                "version": "1.2.3",
                "sha1": "89ABCDEF0123456789ABCDEF0123456789ABCDEF",
                "from": [{ "url": "https://example.com/installer.jar" }]
              },
              "downloads": [
                {
                  "path": "mods/first.jar",
                  "sha1": "1111111111111111111111111111111111111111",
                  "from": [{ "url": "https://example.com/first.jar" }]
                },
                {
                  "path": "mods/second.jar",
                  "sha1": "2222222222222222222222222222222222222222",
                  "from": [
                    { "type": "carrier-pigeon", "url": 5, "loft": ["north"] },
                    { "url": "https://example.com/second.jar" }
                  ]
                }
              ],
              "memoryMb": 6144
            }
            """;

        private readonly string root = Directory.CreateTempSubdirectory("lunch-tests-").FullName;
        private readonly string folder;

        public BlueprintReaderTests()
        {
            folder = Directory.CreateDirectory(Path.Combine(root, "chesuya")).FullName;
        }

        public void Dispose() => Directory.Delete(root, recursive: true);

        [Fact]
        public void Rejects_a_field_that_is_written_twice()
        {
            Write(ValidJson.Replace("\"memoryMb\": 6144", "\"loader\": null, \"memoryMb\": 6144"));

            AssertRejected("\"loader\" is in there twice");
        }

        [Fact]
        public void Reads_every_field()
        {
            Write(ValidJson);

            var blueprint = BlueprintReader.Read(folder);

            Assert.Equal("chesuya", blueprint.Id);
            Assert.Equal("Chesuya", blueprint.Name);
            Assert.Equal("Main pack", blueprint.Description);
            Assert.Equal(6144, blueprint.MemoryMb);

            Assert.Equal("1.20.1", blueprint.Minecraft.Version);
            AssertFile(
                blueprint.Minecraft.File,
                "0123456789abcdef0123456789abcdef01234567",
                Web("https://example.com/1.20.1.json"));

            Assert.Equal("neoforge", blueprint.Loader!.Type);
            Assert.Equal("1.2.3", blueprint.Loader.Version);
            AssertFile(
                blueprint.Loader.File,
                "89abcdef0123456789abcdef0123456789abcdef",
                Web("https://example.com/installer.jar"));

            Assert.Equal(["mods/first.jar", "mods/second.jar"], blueprint.Downloads.Select(d => d.Path));
            AssertFile(
                blueprint.Downloads[0].File,
                "1111111111111111111111111111111111111111",
                Web("https://example.com/first.jar"));
            AssertFile(
                blueprint.Downloads[1].File,
                "2222222222222222222222222222222222222222",
                new UnknownPlace("carrier-pigeon"),
                Web("https://example.com/second.jar"));
        }

        [Fact]
        public void Accepts_the_example_in_the_spec()
        {
            var spec = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "SPEC.md"));
            var json = Regex.Match(spec, "```json(.*?)```", RegexOptions.Singleline).Groups[1].Value;
            json = Regex.Replace(json, "(\"sha1\": )\"<[^>]*>\"", $"$1\"{new string('a', 40)}\"");
            json = Regex.Replace(json, "(\"url\": )\"<[^>]*>\"", "$1\"https://example.com/file\"");
            json = json.Replace("<exact version>", "1.2.3").Replace("<file id>", "abc");
            Assert.DoesNotContain("<", json);
            Write(json);

            var download = Assert.Single(BlueprintReader.Read(folder).Downloads);

            Assert.Equal(
                [
                    new UnknownPlace("google-drive"),
                    new UnknownPlace("curseforge"),
                    Web("https://example.com/my-mod-1.2.jar"),
                ],
                download.File.From);
        }

        [Fact]
        public void Only_format_name_and_minecraft_are_required()
        {
            var json = Valid();
            json.Remove("description");
            json.Remove("loader");
            json.Remove("downloads");
            json.Remove("memoryMb");
            Write(json.ToJsonString());

            var blueprint = BlueprintReader.Read(folder);

            Assert.Equal(string.Empty, blueprint.Description);
            Assert.Null(blueprint.Loader);
            Assert.Empty(blueprint.Downloads);
            Assert.Null(blueprint.MemoryMb);
        }

        [Fact]
        public void The_description_can_be_empty()
        {
            Write(Change("description", "\"\""));

            Assert.Equal(string.Empty, BlueprintReader.Read(folder).Description);
        }

        [Fact]
        public void Accepts_a_file_saved_by_Notepad_with_a_byte_order_mark()
        {
            File.WriteAllText(JsonFile, ValidJson, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            Assert.Equal("Chesuya", BlueprintReader.Read(folder).Name);
        }

        [Theory]
        [InlineData("1.7.10")]
        [InlineData("26.3")]
        [InlineData("24w14a")]
        [InlineData("1.14 Pre-Release 1")]
        [InlineData("0.4.8+build.155")]
        public void Accepts_real_version_names(string version)
        {
            Write(Change("minecraft.version", $"\"{version}\""));

            Assert.Equal(version, BlueprintReader.Read(folder).Minecraft.Version);
        }

        [Fact]
        public void Rejects_a_missing_folder() => AssertRejected("blueprint.json is missing", Path.Combine(root, "gone"));

        [Fact]
        public void Rejects_a_folder_without_a_blueprint_file() => AssertRejected("blueprint.json is missing");

        [Fact]
        public void Broken_json_is_reported_with_its_line()
        {
            Write("{\n  \"formatVersion\": 1,\n  \"name\" \"Chesuya\"\n}");

            AssertRejected("not valid JSON (line 3)");
        }

        [Theory]
        [InlineData("""{ "formatVersion": 1, "name": "\ud800" }""")]
        [InlineData("""{ "formatVersion": 1, "\ud800": "name" }""")]
        public void Rejects_damaged_text(string json)
        {
            Write(json);

            AssertRejected("contains damaged text");
        }

        [Theory]
        [InlineData("")]
        [InlineData("[]")]
        [InlineData("null")]
        [InlineData("\"text\"")]
        public void Rejects_anything_that_is_not_an_object(string json)
        {
            Write(json);

            AssertRejected("JSON");
        }

        [Theory]
        [InlineData("formatVersion")]
        [InlineData("name")]
        [InlineData("minecraft")]
        [InlineData("minecraft.version")]
        [InlineData("minecraft.from")]
        [InlineData("minecraft.from[0].url")]
        [InlineData("minecraft.sha1")]
        [InlineData("loader.type")]
        [InlineData("loader.version")]
        [InlineData("loader.from")]
        [InlineData("loader.from[0].url")]
        [InlineData("loader.sha1")]
        [InlineData("downloads[1].path")]
        [InlineData("downloads[1].sha1")]
        [InlineData("downloads[1].from")]
        [InlineData("downloads[1].from[1].url")]
        public void Names_the_field_that_is_missing(string field)
        {
            var json = Valid();
            var (parent, name) = Locate(json, field);
            parent.AsObject().Remove(name);
            Write(json.ToJsonString());

            AssertRejected($"\"{field}\" is missing");
        }

        [Theory]
        [InlineData("formatVersion", "0")]
        [InlineData("formatVersion", "\"1\"")]
        [InlineData("name", "\"  \"")]
        [InlineData("name", "5")]
        [InlineData("description", "[]")]
        [InlineData("minecraft", "\"1.20.1\"")]
        [InlineData("minecraft.version", "\"latest\"")]
        [InlineData("minecraft.version", "\"latest-release\"")]
        [InlineData("minecraft.version", "\"..\"")]
        [InlineData("minecraft.version", "\"../../evil\"")]
        [InlineData("minecraft.version", "\"..\\\\evil\"")]
        [InlineData("minecraft.version", "\"C:evil\"")]
        [InlineData("minecraft.version", "\"nul.1\"")]
        [InlineData("minecraft.version", "\"1.20.1 \"")]
        [InlineData("minecraft.from[0].url", "\"client.jar\"")]
        [InlineData("minecraft.from[0].url", "\"http://example.com/client.jar\"")]
        [InlineData("minecraft.from[0].url", "\"file:///C:/client.jar\"")]
        [InlineData("minecraft.sha1", "\"0123\"")]
        [InlineData("minecraft.sha1", "\"g123456789abcdef0123456789abcdef01234567\"")]
        [InlineData("loader", "[]")]
        [InlineData("loader.type", "\"neo/forge\"")]
        [InlineData("loader.version", "\"latest\"")]
        [InlineData("loader.from", "[]")]
        [InlineData("downloads", "{}")]
        [InlineData("downloads[1]", "\"mods/second.jar\"")]
        [InlineData("downloads[1].sha1", "\"0123\"")]
        [InlineData("downloads[1].from", "[]")]
        [InlineData("downloads[1].from", "{}")]
        [InlineData("downloads[1].from[1]", "\"https://example.com/second.jar\"")]
        [InlineData("downloads[1].from[1].url", "\"http://example.com/second.jar\"")]
        [InlineData("downloads[1].from[1].type", "5")]
        [InlineData("downloads[1].from[1].type", "\"\"")]
        [InlineData("memoryMb", "0")]
        [InlineData("memoryMb", "1.5")]
        [InlineData("memoryMb", "99999999999")]
        public void Names_the_field_that_is_wrong(string field, string value)
        {
            Write(Change(field, value));

            AssertRejected($"\"{field}\" ");
        }

        [Theory]
        [InlineData("loadr")]
        [InlineData("Loader")]
        [InlineData("minecraft.hash")]
        [InlineData("loader.name")]
        [InlineData("minecraft.url")]
        [InlineData("loader.url")]
        [InlineData("downloads[1].url")]
        [InlineData("downloads[1].from[1].id")]
        public void Rejects_unknown_fields(string field)
        {
            Write(Change(field, "\"x\""));

            AssertRejected($"\"{field}\" is not a known field");
        }

        [Theory]
        [InlineData("/mods/a.jar")]
        [InlineData("mods/")]
        [InlineData("mods//a.jar")]
        [InlineData("./a.jar")]
        [InlineData("../a.jar")]
        [InlineData("mods/../../a.jar")]
        [InlineData("..\\\\a.jar")]
        [InlineData("mods\\\\a.jar")]
        [InlineData("C:/a.jar")]
        [InlineData("mods/a.jar:hidden")]
        [InlineData("mods/nul.jar")]
        [InlineData("mods /a.jar")]
        public void Rejects_a_download_outside_the_pack(string path)
        {
            Write(Change("downloads[1].path", $"\"{path}\""));

            AssertRejected("\"downloads[1].path\" must be a place inside the pack");
        }

        [Theory]
        [InlineData("mods/first.jar")]
        [InlineData("Mods/FIRST.jar")]
        public void Rejects_two_downloads_to_the_same_path(string path)
        {
            Write(Change("downloads[1].path", $"\"{path}\""));

            AssertRejected($"\"downloads[1].path\" is \"{path}\", which another download already uses");
        }

        [Theory]
        [InlineData("mods/second.jar")]
        [InlineData("Mods/SECOND.jar")]
        public void Rejects_a_download_that_is_also_in_files(string bundled)
        {
            Write(ValidJson);
            var file = Path.Combine(folder, "files", bundled);
            Directory.CreateDirectory(Path.GetDirectoryName(file)!);
            File.WriteAllText(file, "mod");

            AssertRejected("\"downloads[1].path\" is \"mods/second.jar\", which is also in \"files\"");
        }

        [Fact]
        public void A_newer_format_asks_for_a_newer_lunch_whatever_else_it_contains()
        {
            Write("""{ "formatVersion": 2, "name": ["changed"], "brandNew": true }""");

            AssertRejected("needs a newer version of lunch");
        }

        [Fact]
        public void Accepts_normal_files_and_folders()
        {
            Write(ValidJson);
            var mods = Directory.CreateDirectory(Path.Combine(folder, "files", "mods")).FullName;
            File.WriteAllText(Path.Combine(mods, "some-mod.jar"), "mod");

            Assert.Equal("chesuya", BlueprintReader.Read(folder).Id);
        }

        [Theory]
        [InlineData("files")]
        [InlineData("files/mods")]
        [InlineData("files/config/deep")]
        public void Rejects_a_link_to_a_folder(string link)
        {
            Write(ValidJson);
            var outside = Directory.CreateDirectory(Path.Combine(root, "outside")).FullName;
            var path = Path.Combine(folder, link);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);

            if (TryLink(() => Directory.CreateSymbolicLink(path, outside)))
            {
                AssertRejected($"\"{link}\" is a link");
            }
        }

        [Fact]
        public void Rejects_a_link_to_a_file_even_when_its_target_is_gone()
        {
            Write(ValidJson);
            var path = Path.Combine(Directory.CreateDirectory(Path.Combine(folder, "files")).FullName, "options.txt");

            if (TryLink(() => File.CreateSymbolicLink(path, Path.Combine(root, "gone.txt"))))
            {
                AssertRejected("\"files/options.txt\" is a link");
            }
        }

        private string JsonFile => Path.Combine(folder, "blueprint.json");

        private void Write(string json) => File.WriteAllText(JsonFile, json);

        private void AssertRejected(string expected, string? path = null)
        {
            path ??= folder;

            var error = Assert.Throws<InvalidBlueprintException>(() => BlueprintReader.Read(path));

            Assert.StartsWith($"Blueprint \"{Path.GetFileName(path)}\" can't be used: ", error.Message);
            Assert.Contains(expected, error.Message);
        }

        private static void AssertFile(LockedFile file, string sha1, params Place[] from)
        {
            Assert.Equal(sha1, file.Sha1);
            Assert.Equal(from, file.From);
        }

        private static WebPlace Web(string url) => new(new Uri(url));

        private static JsonObject Valid() => JsonNode.Parse(ValidJson)!.AsObject();

        // Puts the value in as raw text, so that it can also be something a JSON library refuses to write.
        private static string Change(string field, string rawValue)
        {
            const string marker = "@@value@@";
            var json = Valid();
            var (parent, name) = Locate(json, field);

            if (parent is JsonArray list)
            {
                list[int.Parse(name)] = marker;
            }
            else
            {
                parent[name] = marker;
            }

            return json.ToJsonString().Replace($"\"{marker}\"", rawValue);
        }

        // Understands the names lunch uses in its messages, such as "downloads[1].from[0].url".
        private static (JsonNode Parent, string Name) Locate(JsonNode json, string field)
        {
            var parts = field.Split('.', '[').Select(part => part.TrimEnd(']')).ToArray();

            foreach (var part in parts[..^1])
            {
                json = json is JsonArray list ? list[int.Parse(part)]! : json[part]!;
            }

            return (json, parts[^1]);
        }

        // Windows only lets administrators and developer mode create links. Without
        // that right there is nothing to test. CI always has it.
        private static bool TryLink(Action create)
        {
            try
            {
                create();
                return true;
            }
            catch (Exception e) when (OperatingSystem.IsWindows() && e is IOException or UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
