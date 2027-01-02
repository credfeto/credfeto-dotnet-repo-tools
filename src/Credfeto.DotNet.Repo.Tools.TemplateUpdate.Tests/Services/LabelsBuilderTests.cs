using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Models;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

public sealed class LabelsBuilderTests : LoggingTestBase
{
    // The names that managed repositories already have, so never edit one to match a rename in LabelsBuilder
    // Sort order: alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> ReleasedLabelNames =
    [
        ".NET update",
        "AI-Work",
        "auto-pr",
        "Blocked",
        "Bug",
        "C#",
        "C# Project",
        "C# Solution",
        "Change Log",
        "Changelog Not Required",
        "Config Change",
        "dependencies",
        "DO NOT MERGE",
        "dotnet",
        "Editorconfig",
        "Enhancement",
        "github-actions",
        "High",
        "Low",
        "Markdown",
        "Medium",
        "Migration Script",
        "never-close",
        "no-pr-activity",
        "npm",
        "On Hold",
        "Performance",
        "Powershell",
        "Read Me",
        "Refactor",
        "Security",
        "Setup",
        "Solidity",
        "SQL",
        "Static Code Analysis Rules",
        "Tech Debt",
        "Unit Tests",
        "Urgent",
    ];

    private readonly ILabelsBuilder _labelsBuilder;

    public LabelsBuilderTests(ITestOutputHelper output)
        : base(output)
    {
        this._labelsBuilder = new LabelsBuilder();
    }

    [Fact]
    public void BuildLabelsYmlNoProjects()
    {
        (string actual, string _) = this._labelsBuilder.BuildLabelsConfig([]);

        this.Output.WriteLine(actual);

        string expected = new LabelsYamlBuilder()
            .Add(".NET update", "a870c9", "Update to .net global.json")
            .Add("AI-Work", "ffa500", "Work for an AI Agent")
            .Add("auto-pr", "0000aa", "Pull request created automatically")
            .Add("Blocked", "d93f0b", "Blocked on external action")
            .Add("Bug", "d73a4a", "Generic bug fix")
            .Add("C#", "db6baa", "C# Source Files")
            .Add("C# Project", "db6baa", "C# Project Files")
            .Add("C# Solution", "db6baa", "C# Solutions")
            .Add("Change Log", "53fcd4", "Changelog tracking file")
            .Add("Changelog Not Required", "08f5f8", "No changelog entry required for this pull request")
            .Add("Config Change", "d8bb50", "Configuration files changes")
            .Add("dependencies", "0366d6", "Updates to dependencies")
            .Add("DO NOT MERGE", "ff0000", "This pull request should not be merged yet")
            .Add("docker", "db6baa", "Docker updates")
            .Add("DotNet", "db6baa", "Dotnet package updates", fromName: "dotnet")
            .Add("Editorconfig", "00dead", "Editor config file change")
            .Add("Enhancement", "a2eeef", "Enhancement to project")
            .Add("github-actions", "e09cf4", "Github actions workflow files")
            .Add("High", "ffa500", "High Priority")
            .Add("Low", "cc8899", "Low Priority")
            .Add("Markdown", "5319e7", "Markdown files")
            .Add("Medium", "ffff00", "Medium Priority")
            .Add("Migration Script", "b680e5", "SQL Migration scripts")
            .Add("never-close", "1d76db", "This issue should never be closed; it is a permanent tracking issue")
            .Add("no-pr-activity", "ffff00", "Pull Request has had no activity for a long time")
            .Add("npm", "e99695", "npm package update")
            .Add("On Hold", "ff0000", "Do not work on this")
            .Add("Performance", "0075ca", "Performance enhancement or issue")
            .Add("Powershell", "23bc12", "Powershell Source Files")
            .Add("python", "23bc12", "Python Source Files")
            .Add("Read Me", "5319e7", "Repository readme file")
            .Add("Refactor", "30027a", "Code refactoring")
            .Add("Security", "ee0701", "Security issue, e.g. use of insecure packages, or security fix")
            .Add("Setup", "5319e7", "Setup instructions")
            .Add("Solidity", "413cd1", "Solidity Source Files")
            .Add("SQL", "413cd1", "SQL Source Files")
            .Add("Static Code Analysis Rules", "00dead", "Ruleset for static code analysis files")
            .Add("submodule", "23bc12", "Git SubModule")
            .Add("Tech Debt", "30027a", "Technical debt")
            .Add("Unit Tests", "0e8a16", "Unit test and integration test projects")
            .Add("Urgent", "ff0000", "Urgent Priority")
            .Build();

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public void DotNetLabelIsRenamedFromLowerCase()
    {
        (string labelsYaml, string _) = this._labelsBuilder.BuildLabelsConfig([]);

        Assert.Contains(
            "- name: \"DotNet\"\n  from_name: \"dotnet\"\n  color: \"db6baa\"\n  description: \"Dotnet package updates\"\n",
            labelsYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void EveryLabelWithOnlyItsCaseChangedIsRenamed()
    {
        (string labelsYaml, string _) = this._labelsBuilder.BuildLabelsConfig([]);

        IEnumerable<string> notRenamed = ReleasedLabelNames.Where(name =>
            HasOnlyItsCaseChanged(labelsYaml: labelsYaml, releasedName: name)
            && !labelsYaml.Contains(value: $"  from_name: \"{name}\"\n", comparisonType: StringComparison.Ordinal)
        );

        Assert.Empty(notRenamed);
    }

    private static bool HasOnlyItsCaseChanged(string labelsYaml, string releasedName)
    {
        string nameLine = $"- name: \"{releasedName}\"\n";

        return labelsYaml.Contains(value: nameLine, comparisonType: StringComparison.OrdinalIgnoreCase)
            && !labelsYaml.Contains(value: nameLine, comparisonType: StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Docker", "docker")]
    [InlineData("DotNet", "DotNet")]
    [InlineData("dotnet", "DotNet")]
    [InlineData("Python", "python")]
    public void ProjectNamedAfterABaseLabelUsesTheBaseLabel(string projectName, string baseLabel)
    {
        (string baseLabels, string _) = this._labelsBuilder.BuildLabelsConfig([]);

        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig([
            $"src/{projectName}/{projectName}.csproj",
        ]);

        Assert.Equal(expected: baseLabels, actual: labelsYaml);
        Assert.Equal(
            expected: [baseLabel],
            actual: LabelerConfigEvaluator.GetLabels(
                labelerYaml: labelerYaml,
                changedFiles: [$"src/{projectName}/data.txt"]
            )
        );
    }

    [Theory]
    [InlineData("Blocked")]
    [InlineData("Bug")]
    [InlineData("Dependencies")]
    [InlineData("High")]
    [InlineData("Security")]
    [InlineData("SubModule")]
    [InlineData("Urgent")]
    public void ProjectNamedAfterABaseLabelWithoutFilePatternsChangesNothing(string projectName)
    {
        LabelContent expected = this._labelsBuilder.BuildLabelsConfig([]);

        LabelContent actual = this._labelsBuilder.BuildLabelsConfig([$"src/{projectName}/{projectName}.csproj"]);

        Assert.Equal(expected: expected, actual: actual);
    }

    [Theory]
    [InlineData("src/Foo-Bar/Foo-Bar.csproj", "src/Foo.Bar/Foo.Bar.csproj")]
    [InlineData("src/Foo.Bar/Foo.Bar.csproj", "src/Foo-Bar/Foo-Bar.csproj")]
    public void ProjectsWithTheSameLabelNameShareOneLabelWhateverTheirOrder(string first, string second)
    {
        (string expectedLabels, string _) = this._labelsBuilder.BuildLabelsConfig(["src/Foo-Bar/Foo-Bar.csproj"]);

        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig([first, second]);

        Assert.Equal(expected: expectedLabels, actual: labelsYaml);
        Assert.Contains(
            "\"foo-bar\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/Foo-Bar/**/*\"\n          - \"src/Foo.Bar/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void ProjectsWithTheSameNameShareOneLabelAndOnePattern()
    {
        LabelContent expected = this._labelsBuilder.BuildLabelsConfig(["src/One/Foo.csproj"]);

        LabelContent actual = this._labelsBuilder.BuildLabelsConfig(["src/One/Foo.csproj", "src/Two/Foo.csproj"]);

        Assert.Equal(expected: expected, actual: actual);
    }

    [Theory]
    // Sort order: exactly at the limit, then by how much has to be removed
    [InlineData(
        "Credfeto.DotNet.Repo.Tools.Dependencies.Interfaces",
        "credfeto-dotnet-repo-tools-dependencies-interfaces"
    )]
    [InlineData("Credfeto.DotNet.Repo.Tools.TemplateUpdate.Contracts", "dotnet-repo-tools-templateupdate-contracts")]
    [InlineData("Credfeto.DotNet.Repo.Tools.TemplateUpdate.Interfaces", "dotnet-repo-tools-templateupdate-interfaces")]
    [InlineData(
        "Company.Product.Area.LongComponentNameForTheWarehouse.Interfaces",
        "area-longcomponentnameforthewarehouse-interfaces"
    )]
    [InlineData(
        "Averyveryveryverylongprojectnamewithoutanyseparators",
        "averyveryveryverylongprojectnamewithoutanyseparato"
    )]
    public void ProjectLabelNameFitsGitHubLimitInBothFiles(string projectName, string expectedLabel)
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig([$"{projectName}.csproj"]);

        Assert.Contains($"- name: \"{expectedLabel}\"\n", labelsYaml, StringComparison.Ordinal);
        Assert.Equal(
            expected: [expectedLabel],
            actual: LabelerConfigEvaluator.GetLabels(
                labelerYaml: labelerYaml,
                changedFiles: [$"src/{projectName}/data.txt"]
            )
        );
    }

    [Fact]
    public void LongProjectNamesThatShortenToTheSameNameShareOneLabel()
    {
        const string first = "FirstCompany.Warehouse.Inventory.Management.Interfaces";
        const string second = "OtherCompany.Warehouse.Inventory.Management.Interfaces";

        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig([
            $"{first}.csproj",
            $"{second}.csproj",
        ]);

        Assert.Single(labelsYaml.Split('\n'), line =>
            line.Contains("warehouse-inventory-management-interfaces", StringComparison.Ordinal)
        );
        Assert.Contains(
            $"\"warehouse-inventory-management-interfaces\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/{first}/**/*\"\n          - \"src/{second}/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Theory]
    // Sort order: exactly at the limit, then over it
    [InlineData(81, "Changes in {0}.Api project")]
    [InlineData(82, "Changes in api project")]
    public void ProjectLabelDescriptionFitsGitHubLimit(int projectNameLength, string expectedDescription)
    {
        string firstPart = new('x', projectNameLength - ".Api".Length);

        (string labelsYaml, string _) = this._labelsBuilder.BuildLabelsConfig([$"{firstPart}.Api.csproj"]);

        string description = expectedDescription.Replace("{0}", firstPart, StringComparison.Ordinal);
        Assert.Contains($"  description: \"{description}\"\n", labelsYaml, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildLabelsConfigContainsNoEmOrEnDashes()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["Foo.Bar.csproj"]);

        this.Output.WriteLine(labelsYaml);
        this.Output.WriteLine(labelerYaml);

        Assert.DoesNotContain("\u2014", labelsYaml, StringComparison.Ordinal);
        Assert.DoesNotContain("\u2013", labelsYaml, StringComparison.Ordinal);
        Assert.DoesNotContain("\u2014", labelerYaml, StringComparison.Ordinal);
        Assert.DoesNotContain("\u2013", labelerYaml, StringComparison.Ordinal);
    }

    [Fact]
    public void BuildLabelsConfigUsesLineFeedOnly()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig([]);

        Assert.DoesNotContain(
            expectedSubstring: "\r",
            actualString: labelsYaml,
            comparisonType: StringComparison.Ordinal
        );
        Assert.DoesNotContain(
            expectedSubstring: "\r",
            actualString: labelerYaml,
            comparisonType: StringComparison.Ordinal
        );
        Assert.EndsWith(expectedEndString: "\n", actualString: labelsYaml, comparisonType: StringComparison.Ordinal);
        Assert.EndsWith(expectedEndString: "\n", actualString: labelerYaml, comparisonType: StringComparison.Ordinal);
    }

    [Fact]
    public void BuildLabelerYmlNoProjects()
    {
        (string _, string actual) = this._labelsBuilder.BuildLabelsConfig([]);

        this.Output.WriteLine(actual);

        string expected = new LabelerYamlBuilder()
            .Add(".NET update", "src/global.json")
            .Add("C#", "**/*.cs", "**/*.csproj")
            .Add("C# Project", "**/*.csproj")
            .Add("C# Solution", "**/*.sln", "**/*.slnx")
            .Add("Change Log", "CHANGELOG.md")
            .AddWithExcludes("Config Change", "src/**/*.json", "!src/global.json")
            .Add(
                "docker",
                "**/compose.yaml",
                "**/compose.yml",
                "**/docker-compose.*.yml",
                "**/docker-compose.yaml",
                "**/docker-compose.yml",
                "**/Dockerfile"
            )
            .Add("DotNet", "src/**/*.csproj")
            .Add("Editorconfig", ".editorconfig")
            .Add(
                "github-actions",
                ".github/actions/**/*.yaml",
                ".github/actions/**/*.yml",
                ".github/workflows/*.yaml",
                ".github/workflows/*.yml"
            )
            .Add("Markdown", "**/*.md")
            .Add("Migration Script", "tools/MigrationScripts/**/*")
            .Add("npm", "**/package-lock.json", "**/package.json")
            .Add("Powershell", "**/*.ps1", "**/*.psm1")
            .Add("python", "**/*.py")
            .Add("Read Me", "README.md")
            .Add("Setup", "SETUP.md")
            .Add("Solidity", "**/*.sol")
            .Add("SQL", "**/*.sql", "db/**/*")
            .Add("Static Code Analysis Rules", ".globalconfig", "src/CodeAnalysis.ruleset")
            .Add(
                "Unit Tests",
                "src/*.Tests.*/**/*",
                "src/*.Tests.Integration.*/**/*",
                "src/*.Tests.Integration/**/*",
                "src/*.Tests/**/*"
            )
            .Build();

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public void BuildLabelsYmlWithTestsSuffixProjectHasTestColour()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["Foo.Bar.Tests.csproj"]);

        this.Output.WriteLine(labelsYaml);
        this.Output.WriteLine(labelerYaml);

        Assert.Contains(
            "- name: \"foo-bar-tests\"\n  color: \"0e8a16\"\n  description: \"Changes in Foo.Bar.Tests project\"\n",
            labelsYaml,
            StringComparison.Ordinal
        );

        Assert.Contains(
            "\"foo-bar-tests\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/Foo.Bar.Tests/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void BuildLabelsYmlWithTestsInNameProjectHasTestColour()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["Foo.Tests.Mock.csproj"]);

        this.Output.WriteLine(labelsYaml);
        this.Output.WriteLine(labelerYaml);

        Assert.Contains(
            "- name: \"foo-tests-mock\"\n  color: \"0e8a16\"\n  description: \"Changes in Foo.Tests.Mock project\"\n",
            labelsYaml,
            StringComparison.Ordinal
        );

        Assert.Contains(
            "\"foo-tests-mock\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/Foo.Tests.Mock/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void BuildLabelsYmlWithMocksSuffixProjectHasTestColour()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["Foo.Bar.Mocks.csproj"]);

        this.Output.WriteLine(labelsYaml);
        this.Output.WriteLine(labelerYaml);

        Assert.Contains(
            "- name: \"foo-bar-mocks\"\n  color: \"0e8a16\"\n  description: \"Changes in Foo.Bar.Mocks project\"\n",
            labelsYaml,
            StringComparison.Ordinal
        );

        Assert.Contains(
            "\"foo-bar-mocks\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/Foo.Bar.Mocks/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void BuildLabelsYmlWithRegularProjectHasDefaultColour()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["Foo.Bar.csproj"]);

        this.Output.WriteLine(labelsYaml);
        this.Output.WriteLine(labelerYaml);

        Assert.Contains(
            "- name: \"foo-bar\"\n  color: \"96f7d2\"\n  description: \"Changes in Foo.Bar project\"\n",
            labelsYaml,
            StringComparison.Ordinal
        );

        Assert.Contains(
            "\"foo-bar\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/Foo.Bar/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void BuildLabelsYmlEscapesQuoteAndBackslashInProjectDerivedValues()
    {
        (string labelsYaml, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["Odd\"Name\\Proj.csproj"]);

        this.Output.WriteLine(labelsYaml);
        this.Output.WriteLine(labelerYaml);

        Assert.Contains(
            "- name: \"odd\\\"name\\\\proj\"\n  color: \"96f7d2\"\n  description: \"Changes in Odd\\\"Name\\\\Proj project\"\n",
            labelsYaml,
            StringComparison.Ordinal
        );

        Assert.Contains(
            "\"odd\\\"name\\\\proj\":\n  - changed-files:\n      - any-glob-to-any-file:\n          - \"src/Odd\\\"Name\\\\Proj/**/*\"\n",
            labelerYaml,
            StringComparison.Ordinal
        );
    }

    [Fact]
    public void ProjectNameContainingAnApostropheKeepsItsPatternInTheLabelerFile()
    {
        (string _, string labelerYaml) = this._labelsBuilder.BuildLabelsConfig(["O'Brien.Tools.csproj"]);

        this.Output.WriteLine(labelerYaml);

        JsonNode? rule = LabelerYamlReader.Read(labelerYaml)["o'brien-tools"]?[0]?["changed-files"]?[0];

        Assert.Equal(expected: "src/O'Brien.Tools/**/*", actual: rule?["any-glob-to-any-file"]?[0]?.GetValue<string>());
    }
}
