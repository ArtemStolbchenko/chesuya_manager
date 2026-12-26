using lunch.Languages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace lunch.Models.Blueprints
{
    /// <summary>
    /// The fields of one JSON object. Every problem is a <see cref="FormatException"/>
    /// that names the field, such as "minecraft.sha1".
    /// </summary>
    internal sealed class JsonFields
    {
        private readonly JsonElement element;
        private readonly string path;

        public JsonFields(JsonElement element, string path = "")
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                throw new FormatException(path.Length == 0
                    ? Texts.Now.NotAnObject
                    : Texts.Now.FieldInvalid(path, Texts.Now.MustBeObject));
            }

            this.element = element;
            this.path = path;
        }

        public string RequiredText(string name)
        {
            var text = OptionalText(name) ?? throw Missing(name);

            return string.IsNullOrWhiteSpace(text) ? throw Invalid(name, Texts.Now.CannotBeEmpty) : text;
        }

        public int RequiredNumber(string name) => OptionalNumber(name) ?? throw Missing(name);

        public JsonFields RequiredObject(string name) => OptionalObject(name) ?? throw Missing(name);

        public IReadOnlyList<JsonFields> RequiredList(string name) => OptionalList(name) ?? throw Missing(name);

        /// <summary>A place inside a folder that can't point anywhere else, with / between folders.</summary>
        public string RequiredPath(string name)
        {
            var path = RequiredText(name);

            return IsSafePath(path)
                ? path
                : throw Invalid(name, Texts.Now.MustBeInsidePack);
        }

        /// <summary>
        /// Versions and loader types become folder names, so they must not be able to
        /// point anywhere else.
        /// </summary>
        public string RequiredFolderName(string name)
        {
            var text = RequiredText(name);

            return IsSafeOnWindows(text) ? text : throw Invalid(name, Texts.Now.NotAFolderName);
        }

        public Uri RequiredUrl(string name)
        {
            return Uri.TryCreate(RequiredText(name), UriKind.Absolute, out var url)
                && url.Scheme == Uri.UriSchemeHttps
                    ? url
                    : throw Invalid(name, Texts.Now.MustBeHttps);
        }

        /// <summary>In lower case.</summary>
        public string RequiredSha1(string name)
        {
            var sha1 = RequiredText(name);

            return sha1.Length == 40 && sha1.All(char.IsAsciiHexDigit)
                ? sha1.ToLowerInvariant()
                : throw Invalid(name, Texts.Now.MustBeSha1);
        }

        /// <summary>For objects whose field names are data, such as a list of files by path.</summary>
        public IReadOnlyList<(string Name, JsonFields Fields)> AllObjects() =>
            element.EnumerateObject().Select(p => (p.Name, new JsonFields(p.Value, FullName(p.Name)))).ToList();

        /// <summary>Like <see cref="AllObjects"/>, for when every value is a text.</summary>
        public IReadOnlyList<(string Name, string Text)> AllTexts() =>
            element.EnumerateObject().Select(p => (p.Name, RequiredText(p.Name))).ToList();

        public static bool IsSafePath(string path) =>
            path.Split('/').All(name => name.Length > 0 && IsSafeOnWindows(name));

        public string? OptionalText(string name)
        {
            if (Find(name) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : throw Invalid(name, Texts.Now.MustBeText);
        }

        public int? OptionalNumber(string name)
        {
            if (Find(name) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
                ? number
                : throw Invalid(name, Texts.Now.MustBeWholeNumber);
        }

        public JsonFields? OptionalObject(string name)
        {
            return Find(name) is { } value ? new JsonFields(value, FullName(name)) : null;
        }

        public IReadOnlyList<JsonFields>? OptionalList(string name)
        {
            if (Find(name) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.Array
                ? value.EnumerateArray().Select((item, i) => new JsonFields(item, $"{FullName(name)}[{i}]")).ToList()
                : throw Invalid(name, Texts.Now.MustBeList);
        }

        /// <summary>For lists in which some items are a text and others an object.</summary>
        public IReadOnlyList<(string? Text, JsonFields? Fields)> RequiredMixedList(string name)
        {
            var value = Find(name) ?? throw Missing(name);

            return value.ValueKind == JsonValueKind.Array
                ? value.EnumerateArray()
                    .Select((item, i) => item.ValueKind == JsonValueKind.String
                        ? (item.GetString(), (JsonFields?)null)
                        : (null, new JsonFields(item, $"{FullName(name)}[{i}]")))
                    .ToList()
                : throw Invalid(name, Texts.Now.MustBeList);
        }

        /// <summary>One text, or a list of them.</summary>
        public IReadOnlyList<string> RequiredTexts(string name)
        {
            var value = Find(name) ?? throw Missing(name);

            if (value.ValueKind == JsonValueKind.String)
                return [value.GetString()!];

            return value.ValueKind == JsonValueKind.Array
                && value.EnumerateArray().All(item => item.ValueKind == JsonValueKind.String)
                    ? value.EnumerateArray().Select(item => item.GetString()!).ToList()
                    : throw Invalid(name, Texts.Now.MustBeTexts);
        }

        /// <summary>One text, or a list of them.</summary>
        public IReadOnlyList<string>? OptionalTexts(string name) => Find(name) is null ? null : RequiredTexts(name);

        /// <summary>
        /// Without this, a typo such as "loadr" would silently remove the loader. So would a second "loader",
        /// because only one of them can be read.
        /// </summary>
        public void RejectUnknown(params string[] known)
        {
            var seen = new HashSet<string>();

            foreach (var property in element.EnumerateObject())
            {
                if (!known.Contains(property.Name))
                {
                    throw Invalid(property.Name, Texts.Now.UnknownField);
                }

                if (!seen.Add(property.Name))
                    throw Invalid(property.Name, Texts.Now.WrittenTwice);
            }
        }

        public FormatException Invalid(string name, string problem) =>
            new(Texts.Now.FieldInvalid(FullName(name), problem));

        // Not Path.GetInvalidFileNameChars(), which gives a different answer on Linux,
        // where the tests run.
        private static bool IsSafeOnWindows(string name)
        {
            string[] reserved =
            [
                "CON", "PRN", "AUX", "NUL",
                "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9",
            ];

            return !name.Any(c => char.IsControl(c) || "<>:\"/\\|?*".Contains(c))
                && !name.StartsWith(' ')
                && !name.EndsWith(' ')
                && !name.EndsWith('.')
                && !reserved.Contains(name.Split('.')[0].TrimEnd(), StringComparer.OrdinalIgnoreCase);
        }

        private FormatException Missing(string name) => Invalid(name, Texts.Now.IsMissing);

        private string FullName(string name) => path.Length == 0 ? name : $"{path}.{name}";

        private JsonElement? Find(string name)
        {
            return element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
                ? value
                : null;
        }
    }
}
