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
                    ? "the file must contain a JSON object."
                    : $"\"{path}\" must be a JSON object.");
            }

            this.element = element;
            this.path = path;
        }

        public string RequiredText(string name)
        {
            var text = OptionalText(name) ?? throw Missing(name);

            return string.IsNullOrWhiteSpace(text) ? throw Invalid(name, "can't be empty") : text;
        }

        public int RequiredNumber(string name) => OptionalNumber(name) ?? throw Missing(name);

        public JsonFields RequiredObject(string name) => OptionalObject(name) ?? throw Missing(name);

        public IReadOnlyList<JsonFields> RequiredList(string name) => OptionalList(name) ?? throw Missing(name);

        public string? OptionalText(string name)
        {
            if (Find(name) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.String
                ? value.GetString()
                : throw Invalid(name, "must be text");
        }

        public int? OptionalNumber(string name)
        {
            if (Find(name) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number)
                ? number
                : throw Invalid(name, "must be a whole number");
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
                : throw Invalid(name, "must be a list");
        }

        /// <summary>Without this, a typo such as "loadr" would silently remove the loader.</summary>
        public void RejectUnknown(params string[] known)
        {
            foreach (var property in element.EnumerateObject())
            {
                if (!known.Contains(property.Name))
                {
                    throw new FormatException($"\"{FullName(property.Name)}\" is not a known field.");
                }
            }
        }

        public FormatException Invalid(string name, string problem) => new($"\"{FullName(name)}\" {problem}.");

        private FormatException Missing(string name) => Invalid(name, "is missing");

        private string FullName(string name) => path.Length == 0 ? name : $"{path}.{name}";

        private JsonElement? Find(string name)
        {
            return element.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null
                ? value
                : null;
        }
    }
}
