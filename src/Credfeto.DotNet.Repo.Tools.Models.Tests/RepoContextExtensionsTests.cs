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
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData("git@github.com:example/foo-template")]
    [InlineData("git@github.com:example/foo-template.git")]
    [InlineData("https://github.com/example/foo-template")]
    [InlineData("https://github.com/example/foo-template.git")]
    [InlineData("https://github.com/example/Foo-Template.GIT")]
    [InlineData("https://github.com/example/foo-template/")]
    public void IsTemplateRepoReturnsTrueWhenRepoNameEndsWithTemplate(string clonePath)
    {
        RepoContext context = this.CreateContext(clonePath: clonePath);

        Assert.True(condition: context.IsTemplateRepo(), userMessage: "Should be a template repo");
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData("")]
    [InlineData("git@github.com:example/foo-template-tools.git")]
    [InlineData("git@github.com:example/foo-templates.git")]
    [InlineData("git@github.com:example/foo.git")]
    [InlineData("git@github.com:example/footemplate.git")]
    [InlineData("git@github.com:example/template-foo.git")]
    [InlineData("git@github.com:template/repo.git")]
    [InlineData("https://github.com/example/foo")]
    public void IsTemplateRepoReturnsFalseWhenRepoNameDoesNotEndWithTemplate(string clonePath)
    {
        RepoContext context = this.CreateContext(clonePath: clonePath);

        Assert.False(condition: context.IsTemplateRepo(), userMessage: "Should not be a template repo");
    }

    [Theory]
    // Sort order: false, then true
    [InlineData(false)]
    [InlineData(true)]
    public void HasSubModulesDelegatesToRepository(bool hasSubmodules)
    {
        IGitRepository repository = GetSubstitute<IGitRepository>();
        repository.HasSubmodules.Returns(hasSubmodules);

        RepoContext context = this.CreateContext(repository);

        Assert.Equal(expected: hasSubmodules, actual: context.HasSubModules());
    }

    [Theory]
    // Sort order: false, then true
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
    // Sort order: false, then true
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

    [Fact]
    public async Task HasNpmAndYarnReturnsDirectoriesSortedOrdinallyRegardlessOfCreationOrder()
    {
        await this.CreateFileAsync(relativeDirectory: "tools", fileName: "package.json");
        await this.CreateFileAsync(relativeDirectory: "alpha", fileName: "package.json");
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "src", path2: "Nested"),
            fileName: "package.json"
        );
        await this.CreateFileAsync(relativeDirectory: "Zeta", fileName: "package.json");
        await this.CreateFileAsync(relativeDirectory: "mid", fileName: "package.json");
        await this.CreateFileAsync(relativeDirectory: "src", fileName: "package.json");
        await this.CreateFileAsync(relativeDirectory: "Beta", fileName: "package.json");
        await this.CreateFileAsync(relativeDirectory: string.Empty, fileName: "package.json");

        RepoContext context = this.CreateContext();

        bool result = context.HasNpmAndYarn(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have npm/yarn");
        // Sort order: ordinal, as returned by HasNpmAndYarn
        IReadOnlyList<string> expected = ["/", "/Beta", "/Zeta", "/alpha", "/mid", "/src", "/src/Nested", "/tools"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".claude/worktrees/x/src")]
    [InlineData(".devcontainer")]
    [InlineData(".git")]
    [InlineData(".github")]
    [InlineData(".vs")]
    [InlineData("Bin")]
    [InlineData("bin")]
    [InlineData("NODE_MODULES")]
    [InlineData("node_modules")]
    [InlineData("Obj")]
    [InlineData("obj")]
    public async Task HasNpmAndYarnIgnoresPackageJsonUnderIgnoredFoldersAsync(string ignoredFolder)
    {
        await this.CreateFileAsync(relativeDirectory: "web", fileName: "package.json");
        await this.CreateFileAsync(relativeDirectory: ignoredFolder, fileName: "package.json");
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "web", path2: ignoredFolder, path3: "some-package"),
            fileName: "package.json"
        );

        RepoContext context = this.CreateContext();

        bool result = context.HasNpmAndYarn(out IReadOnlyList<string>? directories);

        Assert.True(condition: result, userMessage: "Should have npm/yarn");
        // Sort order: ordinal, as returned by HasNpmAndYarn
        IReadOnlyList<string> expected = ["/web"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Fact]
    public async Task HasDockerFilesFindsDockerfileInNestedFolder()
    {
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "src", path2: "Service"),
            fileName: "Dockerfile"
        );

        RepoContext context = this.CreateContext();

        Assert.True(condition: context.HasDockerFiles(), userMessage: "Should find a nested Dockerfile");
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".claude/worktrees/x/src")]
    [InlineData(".git")]
    [InlineData(".vs")]
    [InlineData("Bin")]
    [InlineData("bin")]
    [InlineData("NODE_MODULES")]
    [InlineData("node_modules")]
    [InlineData("Obj")]
    [InlineData("obj")]
    public async Task HasDockerFilesIgnoresDockerfileUnderIgnoredFoldersAsync(string ignoredFolder)
    {
        await this.CreateFileAsync(relativeDirectory: ignoredFolder, fileName: "Dockerfile");
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "src", path2: ignoredFolder, path3: "Debug"),
            fileName: "Dockerfile"
        );

        RepoContext context = this.CreateContext();

        Assert.False(
            condition: context.HasDockerFiles(),
            userMessage: "Should ignore Dockerfile under " + ignoredFolder
        );
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".devcontainer")]
    [InlineData(".github/actions/x")]
    public async Task HasDockerFilesFindsDockerfileInContainerToolingFoldersAsync(string toolingFolder)
    {
        await this.CreateFileAsync(relativeDirectory: toolingFolder, fileName: "Dockerfile");

        RepoContext context = this.CreateContext();

        Assert.True(
            condition: context.HasDockerFiles(),
            userMessage: "Should find a Dockerfile under " + toolingFolder
        );
    }

    [Fact]
    public async Task HasPythonFindsRequirementsInGithubScriptsFolder()
    {
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: ".github", path2: "scripts"),
            fileName: "requirements.txt"
        );

        RepoContext context = this.CreateContext();

        Assert.True(condition: context.HasPython(), userMessage: "Should find requirements.txt under .github/scripts");
    }

    [Fact]
    public async Task HasPythonFindsRequirementsInNestedFolder()
    {
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "tools", path2: "scripts"),
            fileName: "requirements.txt"
        );

        RepoContext context = this.CreateContext();

        Assert.True(condition: context.HasPython(), userMessage: "Should find a nested requirements.txt");
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".claude/worktrees/x/src")]
    [InlineData(".git")]
    [InlineData(".vs")]
    [InlineData("Bin")]
    [InlineData("bin")]
    [InlineData("NODE_MODULES")]
    [InlineData("node_modules")]
    [InlineData("Obj")]
    [InlineData("obj")]
    public async Task HasPythonIgnoresRequirementsUnderIgnoredFoldersAsync(string ignoredFolder)
    {
        await this.CreateFileAsync(relativeDirectory: ignoredFolder, fileName: "requirements.txt");
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "src", path2: ignoredFolder, path3: "Debug"),
            fileName: "requirements.txt"
        );

        RepoContext context = this.CreateContext();

        Assert.False(
            condition: context.HasPython(),
            userMessage: "Should ignore requirements.txt under " + ignoredFolder
        );
    }

    private Task CreateGlobalJsonAsync(string relativeDirectory)
    {
        return this.CreateFileAsync(relativeDirectory: relativeDirectory, fileName: "global.json");
    }

    private Task CreateFileAsync(string relativeDirectory, string fileName)
    {
        string directory = Path.Combine(path1: this.TempFolder, path2: relativeDirectory);
        Directory.CreateDirectory(directory);

        return File.WriteAllTextAsync(
            path: Path.Combine(path1: directory, path2: fileName),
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
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".claude/worktrees/x/src")]
    [InlineData(".devcontainer")]
    [InlineData(".git")]
    [InlineData(".github")]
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
