using lunch.Models.Blueprints;
using System;
using System.IO;
using System.Text;
using System.Text.Json.Nodes;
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
                "url": "https://example.com/client.jar",
                "sha1": "0123456789abcdef0123456789abcdef01234567"
              },
              "loader": {
                "type": "neoforge",
                "version": "1.2.3",
                "url": "https://example.com/installer.jar",
                "sha1": "89ABCDEF0123456789ABCDEF0123456789ABCDEF"
              },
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
        public void Reads_every_field()
        {
            Write(ValidJson);

            var blueprint = BlueprintReader.Read(folder);

            Assert.Equal("chesuya", blueprint.Id);
            Assert.Equal("Chesuya", blueprint.Name);
            Assert.Equal("Main pack", blueprint.Description);
            Assert.Equal(6144, blueprint.MemoryMb);
            Assert.Equal(
                new LockedVersion(
                    "1.20.1",
                    new Uri("https://example.com/client.jar"),
                    "0123456789abcdef0123456789abcdef01234567"),
                blueprint.Minecraft);
            Assert.Equal(
                new LoaderVersion(
                    "neoforge",
                    "1.2.3",
                    new Uri("https://example.com/installer.jar"),
                    "89abcdef0123456789abcdef0123456789abcdef"),
                blueprint.Loader);
        }

        [Fact]
        public void Only_format_name_and_minecraft_are_required()
        {
            var json = Valid();
            json.Remove("description");
            json.Remove("loader");
            json.Remove("memoryMb");
            Write(json.ToJsonString());

            var blueprint = BlueprintReader.Read(folder);

            Assert.Equal(string.Empty, blueprint.Description);
            Assert.Null(blueprint.Loader);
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
        [InlineData("minecraft.url")]
        [InlineData("minecraft.sha1")]
        [InlineData("loader.type")]
        [InlineData("loader.version")]
        [InlineData("loader.url")]
        [InlineData("loader.sha1")]
        public void Names_the_field_that_is_missing(string field)
        {
            var json = Valid();
            var (parent, name) = Locate(json, field);
            parent.Remove(name);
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
        [InlineData("minecraft.url", "\"client.jar\"")]
        [InlineData("minecraft.url", "\"http://example.com/client.jar\"")]
        [InlineData("minecraft.url", "\"file:///C:/client.jar\"")]
        [InlineData("minecraft.sha1", "\"0123\"")]
        [InlineData("minecraft.sha1", "\"g123456789abcdef0123456789abcdef01234567\"")]
        [InlineData("loader", "[]")]
        [InlineData("loader.type", "\"neo/forge\"")]
        [InlineData("loader.version", "\"latest\"")]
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
        public void Rejects_unknown_fields(string field)
        {
            Write(Change(field, "\"x\""));

            AssertRejected($"\"{field}\" is not a known field");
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

        private static JsonObject Valid() => JsonNode.Parse(ValidJson)!.AsObject();

        // Puts the value in as raw text, so that it can also be something a JSON library refuses to write.
        private static string Change(string field, string rawValue)
        {
            const string marker = "@@value@@";
            var json = Valid();
            var (parent, name) = Locate(json, field);
            parent[name] = marker;

            return json.ToJsonString().Replace($"\"{marker}\"", rawValue);
        }

        private static (JsonObject Parent, string Name) Locate(JsonObject json, string field)
        {
            var parts = field.Split('.');

            return parts.Length == 1 ? (json, field) : (json[parts[0]]!.AsObject(), parts[1]);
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
