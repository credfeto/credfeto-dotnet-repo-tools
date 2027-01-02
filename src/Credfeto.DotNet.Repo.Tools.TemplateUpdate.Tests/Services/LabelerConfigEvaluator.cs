using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

// Works out the labels actions/labeler v5 and later would apply, following its get-label-configs.ts, labeler.ts and
// changedFiles.ts. Options that LabelsBuilder never writes ("any", "all", branches) are treated as errors.
internal static class LabelerConfigEvaluator
{
    private const string CHANGED_FILES = "changed-files";

    public static IReadOnlyList<string> GetLabels(string labelerYaml, IReadOnlyList<string> changedFiles)
    {
        return
        [
            .. LabelerYamlReader
                .Read(labelerYaml)
                .AsObject()
                .Where(label => IsLabelMatch(configs: ToArray(label.Value), changedFiles: changedFiles))
                .Select(label => label.Key)
                .Order(StringComparer.Ordinal),
        ];
    }

    private static bool IsLabelMatch(JsonArray configs, IReadOnlyList<string> changedFiles)
    {
        return configs
            .SelectMany(ToObject)
            .SelectMany(GetRules)
            .Any(rule =>
                IsRuleMatch(rule: rule.Key, [.. ToArray(rule.Value).Select(ToText)], changedFiles: changedFiles)
            );
    }

    private static IEnumerable<KeyValuePair<string, JsonNode?>> GetRules(KeyValuePair<string, JsonNode?> option)
    {
        if (!StringComparer.Ordinal.Equals(x: option.Key, y: CHANGED_FILES))
        {
            throw new InvalidDataException($"Unexpected labeler option: {option.Key}");
        }

        return ToArray(option.Value).SelectMany(ToObject);
    }

    private static bool IsRuleMatch(string rule, IReadOnlyList<string> globs, IReadOnlyList<string> changedFiles)
    {
        return rule switch
        {
            "any-glob-to-any-file" => changedFiles.Any(file =>
                globs.Any(glob => LabelerGlob.IsMatch(glob: glob, fileName: file))
            ),
            "all-globs-to-any-file" => changedFiles.Any(file =>
                globs.All(glob => LabelerGlob.IsMatch(glob: glob, fileName: file))
            ),
            _ => throw new InvalidDataException($"Unexpected changed-files rule: {rule}"),
        };
    }

    private static JsonArray ToArray(JsonNode? node)
    {
        return node as JsonArray ?? throw new InvalidDataException("Expected a list");
    }

    private static JsonObject ToObject(JsonNode? node)
    {
        return node as JsonObject ?? throw new InvalidDataException("Expected a mapping");
    }

    private static string ToText(JsonNode? node)
    {
        return node?.GetValue<string>() ?? throw new InvalidDataException("Expected a string");
    }
}
