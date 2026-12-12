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
    private const string DockerfileName = "Dockerfile";
    private const string RequirementsFileName = "requirements.txt";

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

    private static bool HasContainerOrScriptFiles(
        in RepoContext context,
        string fileName,
        out IReadOnlyList<string>? directories
    )
    {
        return fileName switch
        {
            DockerfileName => context.HasDockerFiles(out directories),
            RequirementsFileName => context.HasPython(out directories),
            _ => throw new ArgumentOutOfRangeException(
                paramName: nameof(fileName),
                actualValue: fileName,
                message: "Not a Docker or Python dependency file"
            ),
        };
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName)]
    [InlineData(RequirementsFileName)]
    public void HasContainerOrScriptFilesReturnsFalseWhenFileAbsent(string fileName)
    {
        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.False(condition: result, userMessage: "Should not find " + fileName);
        Assert.Null(directories);
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName)]
    [InlineData(RequirementsFileName)]
    public async Task HasContainerOrScriptFilesReturnsRootDirectoryWhenFileAtRootAsync(string fileName)
    {
        await this.CreateFileAsync(relativeDirectory: string.Empty, fileName: fileName);

        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.True(condition: result, userMessage: "Should find " + fileName);
        // Sort order: ordinal, as returned by HasDockerFiles and HasPython
        IReadOnlyList<string> expected = ["/"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName)]
    [InlineData(RequirementsFileName)]
    public async Task HasContainerOrScriptFilesReturnsNestedDirectoryWithForwardSlashesAsync(string fileName)
    {
        await this.CreateFileAsync(relativeDirectory: Path.Combine(path1: "src", path2: "Service"), fileName: fileName);

        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.True(condition: result, userMessage: "Should find a nested " + fileName);
        // Sort order: ordinal, as returned by HasDockerFiles and HasPython
        IReadOnlyList<string> expected = ["/src/Service"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName)]
    [InlineData(RequirementsFileName)]
    public async Task HasContainerOrScriptFilesReturnsDirectoriesSortedOrdinallyRegardlessOfCreationOrderAsync(
        string fileName
    )
    {
        await this.CreateFileAsync(relativeDirectory: "tools", fileName: fileName);
        await this.CreateFileAsync(relativeDirectory: "alpha", fileName: fileName);
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: ".github", path2: "actions", path3: "x"),
            fileName: fileName
        );
        await this.CreateFileAsync(relativeDirectory: "Beta", fileName: fileName);
        await this.CreateFileAsync(relativeDirectory: ".devcontainer", fileName: fileName);
        await this.CreateFileAsync(relativeDirectory: string.Empty, fileName: fileName);

        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.True(condition: result, userMessage: "Should find " + fileName);
        // Sort order: ordinal, as returned by HasDockerFiles and HasPython
        IReadOnlyList<string> expected = ["/", "/.devcontainer", "/.github/actions/x", "/Beta", "/alpha", "/tools"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    // Sort order: file name, then folder, each alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName, ".devcontainer", "/.devcontainer")]
    [InlineData(DockerfileName, ".github/actions/x", "/.github/actions/x")]
    [InlineData(DockerfileName, ".GitHub/actions/x", "/.GitHub/actions/x")]
    [InlineData(RequirementsFileName, ".devcontainer", "/.devcontainer")]
    [InlineData(RequirementsFileName, ".github/scripts", "/.github/scripts")]
    public async Task HasContainerOrScriptFilesFindsFileInContainerToolingFoldersAsync(
        string fileName,
        string toolingFolder,
        string expectedDirectory
    )
    {
        await this.CreateFileAsync(relativeDirectory: toolingFolder, fileName: fileName);

        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.True(condition: result, userMessage: "Should find " + fileName + " under " + toolingFolder);
        // Sort order: ordinal, as returned by HasDockerFiles and HasPython
        IReadOnlyList<string> expected = [expectedDirectory];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    // Sort order: file name, then folder, each alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName, ".claude/worktrees/x/src")]
    [InlineData(DockerfileName, ".git")]
    [InlineData(DockerfileName, ".idea")]
    [InlineData(DockerfileName, ".vs")]
    [InlineData(DockerfileName, "Bin")]
    [InlineData(DockerfileName, "bin")]
    [InlineData(DockerfileName, "NODE_MODULES")]
    [InlineData(DockerfileName, "node_modules")]
    [InlineData(DockerfileName, "Obj")]
    [InlineData(DockerfileName, "obj")]
    [InlineData(RequirementsFileName, ".claude/worktrees/x/src")]
    [InlineData(RequirementsFileName, ".git")]
    [InlineData(RequirementsFileName, ".idea")]
    [InlineData(RequirementsFileName, ".vs")]
    [InlineData(RequirementsFileName, "Bin")]
    [InlineData(RequirementsFileName, "bin")]
    [InlineData(RequirementsFileName, "NODE_MODULES")]
    [InlineData(RequirementsFileName, "node_modules")]
    [InlineData(RequirementsFileName, "Obj")]
    [InlineData(RequirementsFileName, "obj")]
    public async Task HasContainerOrScriptFilesIgnoresFileUnderIgnoredFoldersAsync(
        string fileName,
        string ignoredFolder
    )
    {
        await this.CreateFileAsync(relativeDirectory: "src", fileName: fileName);
        await this.CreateFileAsync(relativeDirectory: ignoredFolder, fileName: fileName);
        await this.CreateFileAsync(
            relativeDirectory: Path.Combine(path1: "src", path2: ignoredFolder, path3: "Debug"),
            fileName: fileName
        );

        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.True(condition: result, userMessage: "Should find " + fileName + " under src");
        // Sort order: ordinal, as returned by HasDockerFiles and HasPython
        IReadOnlyList<string> expected = ["/src"];
        Assert.Equal(expected: expected, actual: directories);
    }

    [Theory]
    // Sort order: file name, then lookalike, each alphabetical, ascending, case-insensitive
    [InlineData(DockerfileName, "app.Dockerfile")]
    [InlineData(DockerfileName, "dockerfile")]
    [InlineData(DockerfileName, "Dockerfile.dev")]
    [InlineData(RequirementsFileName, "dev-requirements.txt")]
    [InlineData(RequirementsFileName, "requirements-dev.txt")]
    [InlineData(RequirementsFileName, "Requirements.txt")]
    public async Task HasContainerOrScriptFilesMatchesOnlyTheExactFileNameAsync(
        string fileName,
        string lookalikeFileName
    )
    {
        await this.CreateFileAsync(relativeDirectory: "src", fileName: lookalikeFileName);

        RepoContext context = this.CreateContext();

        bool result = HasContainerOrScriptFiles(
            context: context,
            fileName: fileName,
            directories: out IReadOnlyList<string>? directories
        );

        Assert.False(condition: result, userMessage: "Should not treat " + lookalikeFileName + " as " + fileName);
        Assert.Null(directories);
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

    [Fact]
    public async Task HasGlobalJsonThrowsWhenAFolderCannotBeReadAsync()
    {
        if (OperatingSystem.IsWindows())
        {
            // Return as well as skip so the platform analyzer sees the Unix-only calls below as guarded
            Assert.Skip("Relies on Unix permission bits to make a folder unreadable");

            return;
        }

        await this.CreateGlobalJsonAsync(string.Empty);
        await this.CreateGlobalJsonAsync("locked");

        string lockedFolder = Path.Combine(path1: this.TempFolder, path2: "locked");
        UnixFileMode originalMode = File.GetUnixFileMode(lockedFolder);
        File.SetUnixFileMode(path: lockedFolder, mode: UnixFileMode.None);

        try
        {
            Assert.SkipWhen(
                CanEnumerate(lockedFolder),
                reason: "Running with permission to read a mode 000 folder (for example as root), so it cannot be made unreadable"
            );

            RepoContext context = this.CreateContext();

            Assert.Throws<UnauthorizedAccessException>(() => context.HasGlobalJson(out IReadOnlyList<string>? _));
        }
        finally
        {
            File.SetUnixFileMode(path: lockedFolder, mode: originalMode);
        }
    }

    private static bool CanEnumerate(string folder)
    {
        try
        {
            using IEnumerator<string> entries = Directory.EnumerateFileSystemEntries(folder).GetEnumerator();
            _ = entries.MoveNext();

            return true;
        }
        catch (UnauthorizedAccessException)
        {
            return false;
        }
    }
}
