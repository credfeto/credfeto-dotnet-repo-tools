using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Git.Interfaces;
using FunFair.Test.Common;
using NSubstitute;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Models.Tests;

public sealed class RepoContextExtensionsTests : LoggingFolderCleanupTestBase
{
    public RepoContextExtensionsTests(ITestOutputHelper output)
        : base(output) { }

    private RepoContext CreateContext(
        IGitRepository? repository = null,
        string? workingDirectory = null,
        string? clonePath = null
    )
    {
        return new(
            ClonePath: clonePath ?? this.TempFolder,
            Repository: repository ?? GetSubstitute<IGitRepository>(),
            WorkingDirectory: workingDirectory ?? this.TempFolder,
            DefaultBranch: "main",
            ChangeLogFileName: "CHANGELOG.md"
        );
    }

    [Theory]
    [InlineData("git@github.com:example/foo-template.git")]
    [InlineData("git@github.com:example/foo-template")]
    [InlineData("https://github.com/example/foo-template.git")]
    [InlineData("https://github.com/example/foo-template")]
    [InlineData("https://github.com/example/foo-template/")]
    [InlineData("https://github.com/example/Foo-Template.GIT")]
    public void IsTemplateRepoReturnsTrueWhenRepoNameEndsWithTemplate(string clonePath)
    {
        RepoContext context = this.CreateContext(clonePath: clonePath);

        Assert.True(condition: context.IsTemplateRepo(), userMessage: "Should be a template repo");
    }

    [Theory]
    [InlineData("git@github.com:example/foo.git")]
    [InlineData("https://github.com/example/foo")]
    [InlineData("git@github.com:example/foo-templates.git")]
    [InlineData("git@github.com:example/template-foo.git")]
    [InlineData("git@github.com:example/footemplate.git")]
    [InlineData("git@github.com:example/foo-template-tools.git")]
    [InlineData("git@github.com:template/repo.git")]
    [InlineData("")]
    public void IsTemplateRepoReturnsFalseWhenRepoNameDoesNotEndWithTemplate(string clonePath)
    {
        RepoContext context = this.CreateContext(clonePath: clonePath);

        Assert.False(condition: context.IsTemplateRepo(), userMessage: "Should not be a template repo");
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void HasSubModulesDelegatesToRepository(bool hasSubmodules)
    {
        IGitRepository repository = GetSubstitute<IGitRepository>();
        repository.HasSubmodules.Returns(hasSubmodules);

        RepoContext context = this.CreateContext(repository);

        Assert.Equal(expected: hasSubmodules, actual: context.HasSubModules());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HasDockerFilesDelegatesToDockerfilePresence(bool dockerfilePresent)
    {
        if (dockerfilePresent)
        {
            File.WriteAllText(
                path: Path.Combine(path1: this.TempFolder, path2: "Dockerfile"),
                contents: "FROM scratch"
            );
        }

        RepoContext context = this.CreateContext();

        Assert.Equal(expected: dockerfilePresent, actual: context.HasDockerFiles());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void HasPythonDelegatesToRequirementsPresence(bool requirementsPresent)
    {
        if (requirementsPresent)
        {
            File.WriteAllText(path: Path.Combine(path1: this.TempFolder, path2: "requirements.txt"), contents: "");
        }

        RepoContext context = this.CreateContext();

        Assert.Equal(expected: requirementsPresent, actual: context.HasPython());
    }

    private (string RepoDir, string TemplateDir) CreateRepoAndTemplateDirs()
    {
        return (
            Path.Combine(path1: this.TempFolder, path2: "repo"),
            Path.Combine(path1: this.TempFolder, path2: "template")
        );
    }

    private static (string RepoActionsDir, string TemplateActionsDir) CreateActionsDirs(
        string repoDir,
        string templateDir
    )
    {
        string repoActionsDir = Path.Combine(repoDir, ".github", "actions");
        string templateActionsDir = Path.Combine(templateDir, ".github", "actions");
        Directory.CreateDirectory(repoActionsDir);
        Directory.CreateDirectory(templateActionsDir);

        return (repoActionsDir, templateActionsDir);
    }

    [Fact]
    public void HasNonStandardGithubActionsReturnsFalseWhenRepoDirectoryAbsent()
    {
        (string repoDir, string templateDir) = this.CreateRepoAndTemplateDirs();
        Directory.CreateDirectory(repoDir);

        RepoContext context = this.CreateContext(workingDirectory: repoDir);

        Assert.False(
            condition: context.HasNonStandardGithubActions(templateDir),
            userMessage: "Should not have non-standard actions when repo has no .github folder"
        );
    }

    [Fact]
    public void HasNonStandardGithubActionsReturnsTrueWhenTemplateDirectoryAbsent()
    {
        (string repoDir, string templateDir) = this.CreateRepoAndTemplateDirs();
        string repoActionsDir = Path.Combine(repoDir, ".github", "actions");
        Directory.CreateDirectory(repoActionsDir);
        File.WriteAllText(path: Path.Combine(path1: repoActionsDir, path2: "custom.yml"), contents: "name: custom");

        RepoContext context = this.CreateContext(workingDirectory: repoDir);

        Assert.True(
            condition: context.HasNonStandardGithubActions(templateDir),
            userMessage: "Should have non-standard actions when template has no .github folder"
        );
    }

    [Fact]
    public void HasNonStandardGithubActionsReturnsTrueWhenRepoHasExtraFiles()
    {
        (string repoDir, string templateDir) = this.CreateRepoAndTemplateDirs();
        (string repoActionsDir, string templateActionsDir) = CreateActionsDirs(
            repoDir: repoDir,
            templateDir: templateDir
        );
        File.WriteAllText(path: Path.Combine(path1: repoActionsDir, path2: "common.yml"), contents: "name: common");
        File.WriteAllText(path: Path.Combine(path1: templateActionsDir, path2: "common.yml"), contents: "name: common");
        File.WriteAllText(path: Path.Combine(path1: repoActionsDir, path2: "extra.yml"), contents: "name: extra");

        RepoContext context = this.CreateContext(workingDirectory: repoDir);

        Assert.True(
            condition: context.HasNonStandardGithubActions(templateDir),
            userMessage: "Should have non-standard actions when repo has files not present in template"
        );
    }

    [Fact]
    public void HasNonStandardGithubActionsReturnsFalseWhenNoExtraFiles()
    {
        (string repoDir, string templateDir) = this.CreateRepoAndTemplateDirs();
        (string repoActionsDir, string templateActionsDir) = CreateActionsDirs(
            repoDir: repoDir,
            templateDir: templateDir
        );
        File.WriteAllText(path: Path.Combine(path1: repoActionsDir, path2: "common.yml"), contents: "name: common");
        File.WriteAllText(path: Path.Combine(path1: templateActionsDir, path2: "common.yml"), contents: "name: common");

        RepoContext context = this.CreateContext(workingDirectory: repoDir);

        Assert.False(
            condition: context.HasNonStandardGithubActions(templateDir),
            userMessage: "Should not have non-standard actions when repo matches template"
        );
    }

    [Fact]
    public void HasNpmAndYarnReturnsFalseWhenNoPackageJsonPresent()
    {
        RepoContext context = this.CreateContext();

        bool result = context.HasNpmAndYarn(out IReadOnlyList<string>? directories);

        Assert.False(condition: result, userMessage: "Should not have npm/yarn");
        Assert.Null(directories);
    }

    [Fact]
    public void HasNpmAndYarnReturnsTrueWithDirectoriesWhenPackageJsonPresent()
    {
        string appDir = Path.Combine(path1: this.TempFolder, path2: "app");
        Directory.CreateDirectory(appDir);
        File.WriteAllText(path: Path.Combine(path1: appDir, path2: "package.json"), contents: "{}");

        RepoContext context = this.CreateContext();

        bool result = context.HasNpmAndYarn(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have npm/yarn");
        Assert.NotNull(directories);
        Assert.Contains(
            expected: appDir[this.TempFolder.Length..],
            collection: directories,
            comparer: StringComparer.Ordinal
        );
    }

    private Task CreateGlobalJsonAsync(string relativeDirectory)
    {
        string directory = Path.Combine(path1: this.TempFolder, path2: relativeDirectory);
        Directory.CreateDirectory(directory);

        return File.WriteAllTextAsync(
            path: Path.Combine(path1: directory, path2: "global.json"),
            contents: "{}",
            cancellationToken: this.CancellationToken()
        );
    }

    [Fact]
    public void HasGlobalJsonReturnsFalseWhenNoGlobalJsonPresent()
    {
        RepoContext context = this.CreateContext();

        bool result = context.HasGlobalJson(out IReadOnlyList<string>? directories);

        Assert.False(condition: result, userMessage: "Should not have global.json");
        Assert.Null(directories);
    }

    [Fact]
    public async Task HasGlobalJsonReturnsRootDirectoryWhenGlobalJsonAtRoot()
    {
        await this.CreateGlobalJsonAsync(string.Empty);

        RepoContext context = this.CreateContext();

        bool result = context.HasGlobalJson(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have global.json");
        // Sort order: ordinal, as returned by HasGlobalJson
        IReadOnlyList<string> expected = ["/"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Fact]
    public async Task HasGlobalJsonReturnsNestedDirectoriesSortedOrdinally()
    {
        await this.CreateGlobalJsonAsync("tools");
        await this.CreateGlobalJsonAsync("alpha");
        await this.CreateGlobalJsonAsync(Path.Combine(path1: "src", path2: "Nested"));
        await this.CreateGlobalJsonAsync("Zeta");
        await this.CreateGlobalJsonAsync("mid");
        await this.CreateGlobalJsonAsync("src");
        await this.CreateGlobalJsonAsync("Beta");
        await this.CreateGlobalJsonAsync(string.Empty);

        RepoContext context = this.CreateContext();

        bool result = context.HasGlobalJson(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have global.json");
        // Sort order: ordinal, as returned by HasGlobalJson
        IReadOnlyList<string> expected = ["/", "/Beta", "/Zeta", "/alpha", "/mid", "/src", "/src/Nested", "/tools"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    [InlineData(".claude/worktrees/x/src")]
    [InlineData(".git")]
    [InlineData(".idea")]
    [InlineData(".vs")]
    [InlineData("Bin")]
    [InlineData("bin")]
    [InlineData("NODE_MODULES")]
    [InlineData("node_modules")]
    [InlineData("Obj")]
    [InlineData("obj")]
    public async Task HasGlobalJsonIgnoresGlobalJsonUnderIgnoredFoldersAsync(string ignoredFolder)
    {
        await this.CreateGlobalJsonAsync(ignoredFolder);
        await this.CreateGlobalJsonAsync(Path.Combine(path1: "src", path2: ignoredFolder, path3: "Debug"));

        RepoContext context = this.CreateContext();

        bool result = context.HasGlobalJson(out IReadOnlyList<string>? directories);

        Assert.False(condition: result, userMessage: "Should ignore global.json under " + ignoredFolder);
        Assert.Null(directories);
    }

    [Fact]
    public async Task HasGlobalJsonIncludesFoldersWhoseNamesOnlyContainIgnoredFolderNames()
    {
        await this.CreateGlobalJsonAsync("binaries");
        await this.CreateGlobalJsonAsync("objects");
        await this.CreateGlobalJsonAsync("Tools.Build");

        RepoContext context = this.CreateContext();

        bool result = context.HasGlobalJson(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have global.json");
        // Sort order: ordinal, as returned by HasGlobalJson
        IReadOnlyList<string> expected = ["/Tools.Build", "/binaries", "/objects"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Fact]
    public async Task HasGlobalJsonReturnsOnlyRealDirectoriesWhenIgnoredFoldersAlsoHoldGlobalJson()
    {
        await this.CreateGlobalJsonAsync("src");
        await this.CreateGlobalJsonAsync(".vs");
        await this.CreateGlobalJsonAsync(Path.Combine(path1: ".claude", path2: "worktrees", path3: "x", path4: "src"));
        await this.CreateGlobalJsonAsync("Bin");

        RepoContext context = this.CreateContext();

        bool result = context.HasGlobalJson(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have global.json");
        // Sort order: ordinal, as returned by HasGlobalJson
        IReadOnlyList<string> expected = ["/src"];
        Assert.Equal(expected: expected, actual: directories);
    }
}
