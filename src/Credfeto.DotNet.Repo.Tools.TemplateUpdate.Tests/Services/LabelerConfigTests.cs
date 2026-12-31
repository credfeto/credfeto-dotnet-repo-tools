using System;
using System.Collections.Generic;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

public sealed class LabelerConfigTests : LoggingTestBase
{
    private const char LIST_SEPARATOR = '|';

    private readonly string _labelerYaml;

    public LabelerConfigTests(ITestOutputHelper output)
        : base(output)
    {
        (string _, this._labelerYaml) = new LabelsBuilder().BuildLabelsConfig([
            "Foo.Bar.csproj",
            "Foo.Bar.Tests.csproj",
            "Odd\"Name.csproj",
        ]);
    }

    // Expected labels are in ordinal order
    [Theory]
    [InlineData("CHANGELOG.md", "Change Log|Markdown")]
    [InlineData("README.md", "Markdown|Read Me")]
    [InlineData("SETUP.md", "Markdown|Setup")]
    [InlineData("docs/guide/start.md", "Markdown")]
    [InlineData("docs/CHANGELOG.md", "Markdown")]
    [InlineData("Root.cs", "C#")]
    [InlineData("tools/Nested/Deeper/Thing.cs", "C#")]
    [InlineData("src/Foo.Bar/Nested/Thing.cs", "C#|foo-bar")]
    [InlineData("src/Foo.Bar/.hidden", "foo-bar")]
    [InlineData("src/Foo.Bar/Foo.Bar.csproj", "C#|C# Project|DotNet|foo-bar")]
    [InlineData("src/Foo.Bar.Tests/ThingTests.cs", "C#|Unit Tests|foo-bar-tests")]
    [InlineData("src/Foo.Tests.Integration/data.txt", "Unit Tests")]
    [InlineData("src/Odd\"Name/data.txt", "odd\"name")]
    [InlineData("src/Everything.sln", "C# Solution")]
    [InlineData("src/Everything.slnx", "C# Solution")]
    [InlineData("Dockerfile", "docker")]
    [InlineData("src/Foo.Bar/Dockerfile", "docker|foo-bar")]
    [InlineData("compose.yml", "docker")]
    [InlineData("deploy/compose.yaml", "docker")]
    [InlineData("docker-compose.yml", "docker")]
    [InlineData("deploy/docker-compose.yaml", "docker")]
    [InlineData("deploy/docker-compose.dev.yml", "docker")]
    [InlineData(".github/workflows/x.yml", "github-actions")]
    [InlineData(".github/workflows/x.yaml", "github-actions")]
    [InlineData(".github/workflows/nested/x.yaml", "")]
    [InlineData(".github/actions/foo/action.yml", "github-actions")]
    [InlineData(".github/actions/foo/action.yaml", "github-actions")]
    [InlineData(".github/labels.yml", "")]
    [InlineData("package.json", "npm")]
    [InlineData("web/package-lock.json", "npm")]
    [InlineData("scripts/build.ps1", "Powershell")]
    [InlineData("scripts/build.psm1", "Powershell")]
    [InlineData("scripts/build.py", "python")]
    [InlineData("contracts/Token.sol", "Solidity")]
    [InlineData("db/notes.txt", "SQL")]
    [InlineData("tools/MigrationScripts/v1/001.sql", "Migration Script|SQL")]
    [InlineData(".editorconfig", "Editorconfig")]
    [InlineData(".globalconfig", "Static Code Analysis Rules")]
    [InlineData("src/CodeAnalysis.ruleset", "Static Code Analysis Rules")]
    [InlineData("src/global.json", ".NET update")]
    [InlineData("src/appsettings.json", "Config Change")]
    [InlineData("src/global.json|src/Foo.Bar/appsettings.json", ".NET update|Config Change|foo-bar")]
    [InlineData("src/Foo.Bar/appsettings.json|src/global.json", ".NET update|Config Change|foo-bar")]
    [InlineData("src/global.json|LICENSE", ".NET update")]
    [InlineData("LICENSE", "")]
    [InlineData("LICENSE|docs/image.png", "")]
    public void ChangedFilesGetExactlyTheExpectedLabels(string changedFiles, string expectedLabels)
    {
        this.Output.WriteLine(this._labelerYaml);

        Assert.Equal(
            expected: SplitList(expectedLabels),
            actual: LabelerConfigEvaluator.GetLabels(
                labelerYaml: this._labelerYaml,
                changedFiles: SplitList(changedFiles)
            )
        );
    }

    private static IReadOnlyList<string> SplitList(string list)
    {
        return list.Split(separator: LIST_SEPARATOR, options: StringSplitOptions.RemoveEmptyEntries);
    }
}
