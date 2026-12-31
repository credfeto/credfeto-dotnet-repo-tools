using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

// Works out the labels actions/labeler v5 and later would apply, following its get-label-configs.ts, labeler.ts and
// changedFiles.ts. Options that LabelsBuilder has no use for ("all", branches) are treated as errors.
internal static class LabelerConfigEvaluator
{
    private const string ANY = "any";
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
        IReadOnlyList<IReadOnlyList<JsonNode?>> groups = GetAnyGroups(configs);

        return groups is not []
            && groups.All(group => group.Any(entry => IsEntryMatch(entry: entry, changedFiles: changedFiles)));
    }

    private static IReadOnlyList<IReadOnlyList<JsonNode?>> GetAnyGroups(JsonArray configs)
    {
        List<List<JsonNode?>> groups = [];

        foreach ((JsonObject config, string key) in configs.Select(ToObject).SelectMany(GetOptions))
        {
            switch (key)
            {
                case ANY:
                    groups.Add([.. ToArray(config[key])]);
                    break;

                case CHANGED_FILES:
                    // Every "changed-files" outside an "any" is an alternative in the first "any" group
                    if (groups is [])
                    {
                        groups.Add([]);
                    }

                    groups[0].Add(config);
                    break;

                default:
                    throw new InvalidDataException($"Unexpected labeler option: {key}");
            }
        }

        return groups;
    }

    private static IEnumerable<(JsonObject Config, string Key)> GetOptions(JsonObject config)
    {
        return config.Select(option => (config, option.Key));
    }

    private static bool IsEntryMatch(JsonNode? entry, IReadOnlyList<string> changedFiles)
    {
        // The labeler silently ignores an entry that has no "changed-files", such as a bare glob
        return entry is JsonObject config
            && config[CHANGED_FILES] is JsonArray rules
            && rules
                .SelectMany(ToObject)
                .Any(rule =>
                    IsRuleMatch(rule: rule.Key, [.. ToArray(rule.Value).Select(ToText)], changedFiles: changedFiles)
                );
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
