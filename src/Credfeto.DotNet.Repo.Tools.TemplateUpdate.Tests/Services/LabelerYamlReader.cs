using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

// Reads the subset of YAML used by labeler.yml: block mappings and sequences, flow sequences and quoted scalars.
// It knows nothing about the labeler's own keys, and throws on any YAML outside that subset.
internal sealed class LabelerYamlReader
{
    private const string SEQUENCE_ENTRY = "- ";

    // Sort order: document order
    private readonly List<string> _lines;
    private int _position;

    private LabelerYamlReader(string yaml)
    {
        this._lines =
        [
            .. yaml.Split('\n')
                .Where(line =>
                    !string.IsNullOrWhiteSpace(line)
                    && !line.StartsWith(value: "---", comparisonType: StringComparison.Ordinal)
                    && line.TrimStart() is not ['#', ..]
                ),
        ];
    }

    public static JsonNode Read(string yaml)
    {
        LabelerYamlReader reader = new(yaml);
        JsonNode root = reader.ReadBlock(0);

        return reader._position == reader._lines.Count ? root : throw reader.Unsupported();
    }

    private JsonNode ReadBlock(int indent)
    {
        return this.IsSequenceEntry(indent) ? this.ReadSequence(indent) : this.ReadMapping(indent);
    }

    private JsonArray ReadSequence(int indent)
    {
        JsonArray items = [];

        while (this.IsAt(indent) && this.IsSequenceEntry(indent))
        {
            string content = this._lines[this._position][(indent + SEQUENCE_ENTRY.Length)..];

            if (TryReadScalar(text: content, out string scalar, out string remaining) && remaining.Length == 0)
            {
                items.Add(CreateScalar(scalar));
                ++this._position;
            }
            else
            {
                // The entry holds a mapping, whose first key is on the same line as the dash
                this._lines[this._position] = new string(c: ' ', indent + SEQUENCE_ENTRY.Length) + content;
                items.Add(this.ReadMapping(indent + SEQUENCE_ENTRY.Length));
            }
        }

        return items;
    }

    private JsonNode ReadMapping(int indent)
    {
        JsonObject mapping = [];

        while (this.IsAt(indent) && !this.IsSequenceEntry(indent))
        {
            (string key, string value) = this.ReadKey(this._lines[this._position][indent..]);
            ++this._position;

            // Add throws on a duplicate key, as the labeler's own YAML parser does
            mapping.Add(propertyName: key, value.Length == 0 ? this.ReadNested(indent) : this.ReadFlowSequence(value));
        }

        return mapping;
    }

    private JsonNode? ReadNested(int parentIndent)
    {
        if (this._position == this._lines.Count)
        {
            return null;
        }

        int indent = GetIndent(this._lines[this._position]);

        return indent > parentIndent ? this.ReadBlock(indent) : null;
    }

    private (string Key, string Value) ReadKey(string text)
    {
        if (TryReadScalar(text: text, out string key, out string remaining))
        {
            return remaining is [':', ..] ? (key, remaining[1..].Trim()) : throw this.Unsupported();
        }

        int end = text.IndexOf(value: ':', comparisonType: StringComparison.Ordinal);

        return end > 0 ? (text[..end], text[(end + 1)..].Trim()) : throw this.Unsupported();
    }

    private JsonArray ReadFlowSequence(string text)
    {
        if (text is not ['[', .., ']'])
        {
            throw this.Unsupported();
        }

        JsonArray items = [];
        string remaining = text[1..^1];

        while (remaining.Length != 0)
        {
            if (!TryReadScalar(text: remaining, out string scalar, out remaining))
            {
                throw this.Unsupported();
            }

            items.Add(CreateScalar(scalar));

            if (remaining.Length != 0)
            {
                remaining = remaining.StartsWith(value: ", ", comparisonType: StringComparison.Ordinal)
                    ? remaining[2..]
                    : throw this.Unsupported();
            }
        }

        return items;
    }

    private static bool TryReadScalar(string text, out string scalar, out string remaining)
    {
        scalar = string.Empty;
        remaining = text;

        if (text is not ['"' or '\'', ..])
        {
            return false;
        }

        char quote = text[0];
        int end = 1;

        while (end < text.Length && text[end] != quote)
        {
            end += quote == '"' && text[end] == '\\' ? 2 : 1;
        }

        if (end >= text.Length)
        {
            return false;
        }

        // The escapes written in double-quoted labels mean the same in JSON
        scalar = quote == '"' ? JsonNode.Parse(text[..(end + 1)])?.GetValue<string>() ?? string.Empty : text[1..end];
        remaining = text[(end + 1)..];

        return true;
    }

    private static JsonNode CreateScalar(string value)
    {
        return JsonValue.Create(value);
    }

    private bool IsAt(int indent)
    {
        return this._position < this._lines.Count && GetIndent(this._lines[this._position]) == indent;
    }

    private bool IsSequenceEntry(int indent)
    {
        return this._position < this._lines.Count
            && this._lines[this._position]
                .AsSpan(indent)
                .StartsWith(value: SEQUENCE_ENTRY, comparisonType: StringComparison.Ordinal);
    }

    private static int GetIndent(string line)
    {
        return line.Length - line.TrimStart(' ').Length;
    }

    private InvalidDataException Unsupported()
    {
        return new(
            this._position < this._lines.Count
                ? $"Unsupported YAML: {this._lines[this._position]}"
                : "Unsupported YAML at the end of the document"
        );
    }
}
