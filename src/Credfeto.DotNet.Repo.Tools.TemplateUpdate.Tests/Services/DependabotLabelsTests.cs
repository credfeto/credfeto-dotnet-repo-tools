using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Git.Interfaces;
using Credfeto.DotNet.Repo.Tools.Models;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;
using FunFair.Test.Common;
using NSubstitute;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

public sealed class DependabotLabelsTests : LoggingFolderCleanupTestBase
{
    private const char LINE_FEED = '\n';
    private const string ECOSYSTEM_PREFIX = "  - package-ecosystem: ";
    private const string LABELS_HEADER = "    labels:";
    private const string LABEL_ENTRY_PREFIX = "      - ";
    private const string LABEL_DEFINITION_PREFIX = "- name: ";

    // Sort order: alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> SupportedEcosystems =
    [
        "docker",
        "github-actions",
        "gitsubmodule",
        "npm",
        "nuget",
        "pip",
    ];

    public DependabotLabelsTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task EveryLabelInDependabotConfigIsDefinedByLabelsBuilderAsync()
    {
        string dependabotConfig = await this.BuildEveryEcosystemConfigAsync();
        this.Output.WriteLine(dependabotConfig);

        (string labelsYaml, string _) = new LabelsBuilder().BuildLabelsConfig([]);

        // Sort order: document order, as emitted by DependaBotConfigBuilder
        IReadOnlyList<string> sections =
        [
            .. dependabotConfig.Split(separator: ECOSYSTEM_PREFIX, options: StringSplitOptions.None).Skip(1),
        ];

        Assert.Equal(
            expected: SupportedEcosystems,
            actual: sections.Select(GetEcosystem).Order(StringComparer.OrdinalIgnoreCase),
            comparer: StringComparer.Ordinal
        );
        Assert.All(collection: sections, action: section => Assert.NotEmpty(GetLabels(section)));

        // Names stay in their quoted YAML form, which both builders write in the same way
        IEnumerable<string> undefinedLabels = sections
            .SelectMany(GetLabels)
            .Except(second: GetDefinedLabels(labelsYaml), comparer: StringComparer.Ordinal);

        Assert.Empty(undefinedLabels);
    }

    private static string GetEcosystem(string section)
    {
        return section.Split(LINE_FEED)[0];
    }

    private static IEnumerable<string> GetLabels(string section)
    {
        return section
            .Split(LINE_FEED)
            .SkipWhile(line => !StringComparer.Ordinal.Equals(x: line, y: LABELS_HEADER))
            .Skip(1)
            .TakeWhile(line => line.StartsWith(value: LABEL_ENTRY_PREFIX, comparisonType: StringComparison.Ordinal))
            .Select(line => line[LABEL_ENTRY_PREFIX.Length..]);
    }

    private static IEnumerable<string> GetDefinedLabels(string labelsYaml)
    {
        return labelsYaml
            .Split(LINE_FEED)
            .Where(line => line.StartsWith(value: LABEL_DEFINITION_PREFIX, comparisonType: StringComparison.Ordinal))
            .Select(line => line[LABEL_DEFINITION_PREFIX.Length..]);
    }

    private async Task<string> BuildEveryEcosystemConfigAsync()
    {
        await this.CreateFileAsync("package.json");
        await this.CreateFileAsync("Dockerfile");
        await this.CreateFileAsync("requirements.txt");
        await this.CreateFileAsync(Path.Combine(path1: ".github", path2: "workflows", path3: "custom.yml"));

        // An empty template folder makes the workflow non-standard, which is what adds the github-actions section
        string templateFolder = Path.Combine(path1: this.TempFolder, path2: "template");
        Directory.CreateDirectory(templateFolder);

        IGitRepository repository = GetSubstitute<IGitRepository>();
        repository.ClonePath.Returns("git@github.com:test/test.git");
        repository.WorkingDirectory.Returns(this.TempFolder);
        repository.HasSubmodules.Returns(true);

        DependaBotConfigBuilder builder = new(this.GetTypedLogger<DependaBotConfigBuilder>());

        return await builder.BuildDependabotConfigAsync(
            repoContext: new(Repository: repository, ChangeLogFileName: "CHANGELOG.md"),
            templateFolder: templateFolder,
            // Sort order (both lists): as returned by DotNetFilesDetector.FindAsync
            dotNetFiles: new(SourceDirectory: "/src", Solutions: ["Test.sln"], Projects: ["src/Test/Test.csproj"]),
            packages: [],
            cancellationToken: this.CancellationToken()
        );
    }

    private Task CreateFileAsync(string relativePath)
    {
        FileInfo file = new(Path.Combine(path1: this.TempFolder, path2: relativePath));
        file.Directory?.Create();

        return File.WriteAllTextAsync(path: file.FullName, contents: "{}", cancellationToken: this.CancellationToken());
    }
}
