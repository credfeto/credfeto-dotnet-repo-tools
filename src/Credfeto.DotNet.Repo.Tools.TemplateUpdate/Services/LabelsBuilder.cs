using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Models;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;

public sealed class LabelsBuilder : ILabelsBuilder
{
    private const char LINE_FEED = '\n';
    private const string ANY_GLOB_TO_ANY_FILE = "any-glob-to-any-file";
    private const string ALL_GLOBS_TO_ANY_FILE = "all-globs-to-any-file";

    // GitHub rejects labels with a longer name or description
    private const int MAX_NAME_LENGTH = 50;
    private const int MAX_DESCRIPTION_LENGTH = 100;

    // Keep entries sorted by Name (case-insensitive, ordinal) when adding new labels.
    private static readonly IReadOnlyList<LabelConfig> BaseLabels =
    [
        new(Name: ".NET update", Description: "Update to .net global.json", Colour: "a870c9", ["src/global.json"], []),
        new(Name: "AI-Work", Description: "Work for an AI Agent", Colour: "ffa500", [], []),
        new(Name: "auto-pr", Description: "Pull request created automatically", Colour: "0000aa", [], []),
        new(Name: "Blocked", Description: "Blocked on external action", Colour: "d93f0b", [], []),
        new(Name: "Bug", Description: "Generic bug fix", Colour: "d73a4a", [], []),
        new(Name: "C#", Description: "C# Source Files", Colour: "db6baa", ["**/*.cs", "**/*.csproj"], []),
        new(Name: "C# Project", Description: "C# Project Files", Colour: "db6baa", ["**/*.csproj"], []),
        new(Name: "C# Solution", Description: "C# Solutions", Colour: "db6baa", ["**/*.sln", "**/*.slnx"], []),
        new(Name: "Change Log", Description: "Changelog tracking file", Colour: "53fcd4", ["CHANGELOG.md"], []),
        new(
            Name: "Changelog Not Required",
            Description: "No changelog entry required for this pull request",
            Colour: "08f5f8",
            [],
            []
        ),
        new(
            Name: "Config Change",
            Description: "Configuration files changes",
            Colour: "d8bb50",
            ["src/**/*.json"],
            ["src/global.json"]
        ),
        new(Name: "dependencies", Description: "Updates to dependencies", Colour: "0366d6", [], []),
        new(Name: "DO NOT MERGE", Description: "This pull request should not be merged yet", Colour: "ff0000", [], []),
        new(
            Name: CommonLabels.Docker,
            Description: "Docker updates",
            Colour: "db6baa",
            [
                "**/compose.yml",
                "**/compose.yaml",
                "**/docker-compose.yml",
                "**/docker-compose.yaml",
                "**/docker-compose.*.yml",
                "**/Dockerfile",
            ],
            []
        ),
        new(
            Name: CommonLabels.DotNet,
            Description: "Dotnet package updates",
            Colour: "db6baa",
            ["src/**/*.csproj"],
            [],
            PreviousName: "dotnet"
        ),
        new(Name: "Editorconfig", Description: "Editor config file change", Colour: "00dead", [".editorconfig"], []),
        new(Name: "Enhancement", Description: "Enhancement to project", Colour: "a2eeef", [], []),
        new(
            Name: CommonLabels.GitHubActions,
            Description: "Github actions workflow files",
            Colour: "e09cf4",
            [
                ".github/workflows/*.yml",
                ".github/workflows/*.yaml",
                ".github/actions/**/*.yml",
                ".github/actions/**/*.yaml",
            ],
            []
        ),
        new(Name: "High", Description: "High Priority", Colour: "ffa500", [], []),
        new(Name: "Low", Description: "Low Priority", Colour: "cc8899", [], []),
        new(Name: "Markdown", Description: "Markdown files", Colour: "5319e7", ["**/*.md"], []),
        new(Name: "Medium", Description: "Medium Priority", Colour: "ffff00", [], []),
        new(
            Name: "Migration Script",
            Description: "SQL Migration scripts",
            Colour: "b680e5",
            ["tools/MigrationScripts/**/*"],
            []
        ),
        new(
            Name: "never-close",
            Description: "This issue should never be closed; it is a permanent tracking issue",
            Colour: "1d76db",
            [],
            []
        ),
        new(
            Name: "no-pr-activity",
            Description: "Pull Request has had no activity for a long time",
            Colour: "ffff00",
            [],
            []
        ),
        new(
            Name: CommonLabels.Npm,
            Description: "npm package update",
            Colour: "e99695",
            ["**/package.json", "**/package-lock.json"],
            []
        ),
        new(Name: "On Hold", Description: "Do not work on this", Colour: "ff0000", [], []),
        new(Name: "Performance", Description: "Performance enhancement or issue", Colour: "0075ca", [], []),
        new(
            Name: "Powershell",
            Description: "Powershell Source Files",
            Colour: "23bc12",
            ["**/*.ps1", "**/*.psm1"],
            []
        ),
        new(Name: CommonLabels.Python, Description: "Python Source Files", Colour: "23bc12", ["**/*.py"], []),
        new(Name: "Read Me", Description: "Repository readme file", Colour: "5319e7", ["README.md"], []),
        new(Name: "Refactor", Description: "Code refactoring", Colour: "30027a", [], []),
        new(
            Name: "Security",
            Description: "Security issue, e.g. use of insecure packages, or security fix",
            Colour: "ee0701",
            [],
            []
        ),
        new(Name: "Setup", Description: "Setup instructions", Colour: "5319e7", ["SETUP.md"], []),
        new(Name: "Solidity", Description: "Solidity Source Files", Colour: "413cd1", ["**/*.sol"], []),
        new(Name: "SQL", Description: "SQL Source Files", Colour: "413cd1", ["db/**/*", "**/*.sql"], []),
        new(
            Name: "Static Code Analysis Rules",
            Description: "Ruleset for static code analysis files",
            Colour: "00dead",
            ["src/CodeAnalysis.ruleset", ".globalconfig"],
            []
        ),
        new(Name: CommonLabels.SubModule, Description: "Git SubModule", Colour: "23bc12", [], []),
        new(Name: "Tech Debt", Description: "Technical debt", Colour: "30027a", [], []),
        new(
            Name: "Unit Tests",
            Description: "Unit test and integration test projects",
            Colour: "0e8a16",
            [
                "src/*.Tests.*/**/*",
                "src/*.Tests.Integration.*/**/*",
                "src/*.Tests/**/*",
                "src/*.Tests.Integration/**/*",
            ],
            []
        ),
        new(Name: "Urgent", Description: "Urgent Priority", Colour: "ff0000", [], []),
    ];

    public LabelContent BuildLabelsConfig(IReadOnlyList<string> projects)
    {
        // Projects arrive in file system order, so sort them to always keep the same one when two share a label name
        IEnumerable<LabelConfig> projectLabels = projects.Order(StringComparer.Ordinal).Select(BuildLabelConfig);

        // GitHub label names ignore case
        IEnumerable<LabelConfig> labels = BaseLabels
            .Concat(projectLabels)
            .GroupBy(keySelector: label => label.Name, comparer: StringComparer.OrdinalIgnoreCase)
            .Select(MergeLabels);

        return BuildFiles([.. labels]);
    }

    private static LabelConfig MergeLabels(IEnumerable<LabelConfig> sameName)
    {
        IReadOnlyList<LabelConfig> labels = [.. sameName];

        // A label without file patterns, such as Security or Blocked, must never be added just because files changed
        if (labels[0].Paths is [])
        {
            return labels[0];
        }

        return labels[0] with
        {
            Paths = [.. labels.SelectMany(label => label.Paths).Distinct(StringComparer.Ordinal)],
        };
    }

    private static LabelConfig BuildLabelConfig(string fileName)
    {
        string projectName = Path.GetFileNameWithoutExtension(fileName);
        string labelName = BuildLabelName(projectName);
        string colour = GetLabelColour(projectName);

        LabelConfig lc = new(
            Name: labelName,
            Description: BuildLabelDescription(projectName: projectName, labelName: labelName),
            Colour: colour,
            [$"src/{projectName}/**/*"],
            []
        );

        return lc;
    }

    private static string BuildLabelName(string projectName)
    {
        string labelName = projectName
            .Replace(oldChar: '.', newChar: '-')
            .Replace(oldChar: ' ', newChar: '-')
            .ToLowerInvariant();

        // Projects in a repository usually start with the same words, so the end of the name says the most
        while (labelName.Length > MAX_NAME_LENGTH)
        {
            int separator = labelName.IndexOf('-', StringComparison.Ordinal);

            if (separator == -1)
            {
                return labelName[..MAX_NAME_LENGTH];
            }

            labelName = labelName[(separator + 1)..];
        }

        return labelName;
    }

    private static string BuildLabelDescription(string projectName, string labelName)
    {
        string description = $"Changes in {projectName} project";

        if (description.Length > MAX_DESCRIPTION_LENGTH)
        {
            return $"Changes in {labelName} project";
        }

        return description;
    }

    private static string GetLabelColour(string name)
    {
        if (name.EndsWith(value: ".tests", comparisonType: StringComparison.OrdinalIgnoreCase))
        {
            return "0e8a16";
        }

        if (name.Contains(value: ".tests.", comparisonType: StringComparison.OrdinalIgnoreCase))
        {
            return "0e8a16";
        }

        if (name.EndsWith(value: ".mocks", comparisonType: StringComparison.OrdinalIgnoreCase))
        {
            return "0e8a16";
        }

        return "96f7d2";
    }

    private static LabelContent BuildFiles(IReadOnlyList<LabelConfig> labels)
    {
        IReadOnlyList<LabelConfig> sorted =
        [
            .. labels.OrderBy(keySelector: x => x.Name, comparer: StringComparer.OrdinalIgnoreCase),
        ];

        StringBuilder labeller = AppendLf(
            AppendLf(
                new StringBuilder(),
                "--- # Configures the GitHub Pull Request Labeler - applies labels to pull requests based on changed files."
            ),
            "# Generated by credfeto-dotnet-repo-tools"
        );

        StringBuilder labelsWithColour = AppendLf(
            AppendLf(new StringBuilder(), "--- # Defines the labels available in this GitHub repository."),
            "# Generated by credfeto-dotnet-repo-tools"
        );

        bool firstLabel = true;

        foreach (LabelConfig labelConfig in sorted)
        {
            labelsWithColour = WithBlankLine(labelsWithColour, ref firstLabel);

            labeller = AddLabelMatch(labeller: labeller, labelConfig: labelConfig);
            labelsWithColour = AddLabelsWithColor(labelsWithColour: labelsWithColour, labelConfig: labelConfig);
        }

        return new(labelsWithColour.ToString(), labeller.ToString());
    }

    private static StringBuilder AddLabelMatch(StringBuilder labeller, in LabelConfig labelConfig)
    {
        // Excludes only narrow the files selected by Paths, so a label without any Paths never matches
        if (labelConfig.Paths is [])
        {
            return labeller;
        }

        //Log -message "Adding labelConfig $groupName"

        //Log -message " - Adding Group with file match"
        labeller = AppendLf(AppendLf(labeller, $"{YamlScalar.DoubleQuoted(labelConfig.Name)}:"), "  - changed-files:");

        foreach (LabelRule rule in BuildRules(labelConfig))
        {
            labeller = AppendLf(labeller, $"      - {rule.Match}:");

            // One glob per line, as a long list on one line goes over the yamllint line length limit
            foreach (string glob in rule.Globs)
            {
                labeller = AppendLf(labeller, $"          - {YamlScalar.DoubleQuoted(glob)}");
            }
        }

        return labeller;
    }

    // A pull request gets the label when any one of the rules matches
    private static IEnumerable<LabelRule> BuildRules(in LabelConfig labelConfig)
    {
        IEnumerable<string> includes = labelConfig.Paths.Order(comparer: StringComparer.OrdinalIgnoreCase);

        if (labelConfig.PathsExclude is [])
        {
            return [new(Match: ANY_GLOB_TO_ANY_FILE, [.. includes])];
        }

        // On its own '!glob' matches every other file, so each include needs a rule where one file has to match
        // the include and all of the excludes.
        IReadOnlyList<string> excludes =
        [
            .. labelConfig.PathsExclude.Order(comparer: StringComparer.OrdinalIgnoreCase).Select(path => $"!{path}"),
        ];

        return includes.Select(include => new LabelRule(Match: ALL_GLOBS_TO_ANY_FILE, [include, .. excludes]));
    }

    private static StringBuilder AddLabelsWithColor(StringBuilder labelsWithColour, in LabelConfig labelConfig)
    {
        labelsWithColour = AppendLf(labelsWithColour, $"- name: {YamlScalar.DoubleQuoted(labelConfig.Name)}");

        // Without from_name, the label sync deletes the old label, which removes it from existing issues and pull requests
        if (labelConfig.PreviousName is not null)
        {
            labelsWithColour = AppendLf(
                labelsWithColour,
                $"  from_name: {YamlScalar.DoubleQuoted(labelConfig.PreviousName)}"
            );
        }

        labelsWithColour = AppendLf(labelsWithColour, $"  color: {YamlScalar.DoubleQuoted(labelConfig.Colour)}");

        if (!string.IsNullOrWhiteSpace(labelConfig.Description))
        {
            labelsWithColour = AppendLf(
                labelsWithColour,
                $"  description: {YamlScalar.DoubleQuoted(labelConfig.Description)}"
            );
        }

        return labelsWithColour;
    }

    private static StringBuilder AppendLf(StringBuilder builder, string line)
    {
        return builder.Append(line).Append(LINE_FEED);
    }

    private static StringBuilder WithBlankLine(StringBuilder builder, ref bool first)
    {
        if (!first)
        {
            builder = builder.Append(LINE_FEED);
        }

        first = false;

        return builder;
    }

    [DebuggerDisplay("Match: {Match}, Globs: {Globs}")]
    private readonly record struct LabelRule(string Match, IReadOnlyList<string> Globs);
}
