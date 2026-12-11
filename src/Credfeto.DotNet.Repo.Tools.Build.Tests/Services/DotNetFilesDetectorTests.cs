using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Build.Services;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Build.Tests.Services;

public sealed class DotNetFilesDetectorTests : LoggingFolderCleanupTestBase
{
    private readonly IDotNetFilesDetector _dotNetFilesDetector;

    public DotNetFilesDetectorTests(ITestOutputHelper output)
        : base(output)
    {
        this._dotNetFilesDetector = new DotNetFilesDetector();
    }

    [Fact]
    public async Task ShouldNotHaveAnyFilesAsync()
    {
        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            this.CancellationToken()
        );
        Assert.Equal(expected: this.TempFolder, actual: result.SourceDirectory);
        Assert.False(condition: result.HasSolutions, userMessage: "Should not have solutions");
        Assert.False(condition: result.HasProjects, userMessage: "Should not have projects");
        Assert.False(condition: result.HasSolutionsAndProjects, userMessage: "Should not have projects");
    }

    [Fact]
    public Task ShouldHaveLegacySolutionFilesAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string baseFolder = Path.Combine(path1: this.TempFolder, path2: "src");
        Directory.CreateDirectory(baseFolder);

        string solution = Path.Combine(path1: baseFolder, path2: "Test.sln");
        string project = Path.Combine(path1: baseFolder, path2: "Test.csproj");

        return this.CheckShouldHaveSolutionFilesCommonAsync(
            sourceDirectory: baseFolder,
            solution: solution,
            project: project,
            cancellationToken: cancellationToken
        );
    }

    private async Task CheckShouldHaveSolutionFilesCommonAsync(
        string sourceDirectory,
        string solution,
        string project,
        CancellationToken cancellationToken
    )
    {
        await File.WriteAllTextAsync(path: solution, contents: "Solution", cancellationToken: cancellationToken);
        await File.WriteAllTextAsync(path: project, contents: "Project", cancellationToken: cancellationToken);
        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            cancellationToken: cancellationToken
        );

        Assert.Equal(expected: sourceDirectory, actual: result.SourceDirectory);
        Assert.True(condition: result.HasSolutions, userMessage: "Should have solutions");
        Assert.True(condition: result.HasProjects, userMessage: "Should have projects");
        Assert.True(condition: result.HasSolutionsAndProjects, userMessage: "Should have solutions and projects");

        // Sort order (both lists): as returned by FindAsync
        Assert.Equal([solution], actual: result.Solutions);
        Assert.Equal([project], actual: result.Projects);
    }

    [Fact]
    public Task ShouldHaveXmlSolutionFilesAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string baseFolder = Path.Combine(path1: this.TempFolder, path2: "src");
        Directory.CreateDirectory(baseFolder);

        string solution = Path.Combine(path1: baseFolder, path2: "Test.slnx");
        string project = Path.Combine(path1: baseFolder, path2: "Test.csproj");

        return this.CheckShouldHaveSolutionFilesCommonAsync(
            sourceDirectory: baseFolder,
            solution: solution,
            project: project,
            cancellationToken: cancellationToken
        );
    }

    [Fact]
    public async Task ShouldNotHaveSolutionsWhenOnlyProjectFileExistsAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string baseFolder = Path.Combine(path1: this.TempFolder, path2: "src");
        Directory.CreateDirectory(baseFolder);

        await File.WriteAllTextAsync(
            Path.Combine(path1: baseFolder, path2: "Test.csproj"),
            contents: "Project",
            cancellationToken: cancellationToken
        );

        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            cancellationToken: cancellationToken
        );

        Assert.Equal(expected: baseFolder, actual: result.SourceDirectory);
        Assert.False(condition: result.HasSolutions, userMessage: "Should not have solutions");
        Assert.False(condition: result.HasProjects, userMessage: "Should not have projects");
        Assert.False(condition: result.HasSolutionsAndProjects, userMessage: "Should not have solutions and projects");
    }

    [Fact]
    public async Task ShouldNotHaveDotNetWithoutSourceFolderAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        await File.WriteAllTextAsync(
            Path.Combine(path1: this.TempFolder, path2: "Test.sln"),
            contents: "Solution",
            cancellationToken: cancellationToken
        );
        await File.WriteAllTextAsync(
            Path.Combine(path1: this.TempFolder, path2: "Test.csproj"),
            contents: "Solution",
            cancellationToken: cancellationToken
        );
        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            cancellationToken: cancellationToken
        );
        Assert.Equal(expected: this.TempFolder, actual: result.SourceDirectory);
        Assert.False(condition: result.HasSolutions, userMessage: "Should not have solutions");
        Assert.False(condition: result.HasProjects, userMessage: "Should not have projects");
        Assert.False(condition: result.HasSolutionsAndProjects, userMessage: "Should not have projects");
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".claude/worktrees/copy/src")]
    [InlineData(".git")]
    [InlineData(".vs")]
    [InlineData("bin")]
    [InlineData("Bin")]
    [InlineData("Nested/bin/Release")]
    [InlineData("node_modules")]
    [InlineData("Node_Modules")]
    [InlineData("obj")]
    [InlineData("OBJ")]
    public async Task ShouldIgnoreSolutionsAndProjectsInIgnoredFoldersAsync(string ignoredFolder)
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string baseFolder = Path.Combine(path1: this.TempFolder, path2: "src");
        string decoyFolder = Path.Combine(path1: baseFolder, path2: ignoredFolder);
        Directory.CreateDirectory(decoyFolder);

        string solution = Path.Combine(path1: baseFolder, path2: "Test.sln");
        string project = Path.Combine(path1: baseFolder, path2: "Test.csproj");

        // Sort order: alphabetical by file name, ascending, case-insensitive
        await WriteFilesAsync(
            [
                Path.Combine(path1: decoyFolder, path2: "Decoy.csproj"),
                Path.Combine(path1: decoyFolder, path2: "Decoy.sln"),
                Path.Combine(path1: decoyFolder, path2: "Decoy.slnx"),
                project,
                solution,
            ],
            cancellationToken: cancellationToken
        );

        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            cancellationToken: cancellationToken
        );

        // Sort order (both lists): as returned by FindAsync
        Assert.Equal([solution], actual: result.Solutions);
        Assert.Equal([project], actual: result.Projects);
    }

    [Fact]
    public async Task ShouldNotHaveSolutionsWhenOnlyInIgnoredFolderAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string decoyFolder = Path.Combine(path1: this.TempFolder, path2: "src", path3: "node_modules");
        Directory.CreateDirectory(decoyFolder);

        // Sort order: alphabetical by file name, ascending, case-insensitive
        await WriteFilesAsync(
            [
                Path.Combine(path1: decoyFolder, path2: "Decoy.csproj"),
                Path.Combine(path1: decoyFolder, path2: "Decoy.sln"),
            ],
            cancellationToken: cancellationToken
        );

        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            cancellationToken: cancellationToken
        );

        Assert.False(condition: result.HasSolutions, userMessage: "Should not have solutions");
        Assert.False(condition: result.HasProjects, userMessage: "Should not have projects");
    }

    [Fact]
    public async Task ShouldFindProjectsInFoldersWhoseNamesOnlyStartWithIgnoredNamesAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string baseFolder = Path.Combine(path1: this.TempFolder, path2: "src");
        string binariesFolder = Path.Combine(path1: baseFolder, path2: "Binaries");
        string objectsFolder = Path.Combine(path1: baseFolder, path2: "Objects.Tests");
        string dottedFolder = Path.Combine(path1: baseFolder, path2: "Test.Project");
        Directory.CreateDirectory(binariesFolder);
        Directory.CreateDirectory(objectsFolder);
        Directory.CreateDirectory(dottedFolder);

        string solution = Path.Combine(path1: baseFolder, path2: "Test.sln");
        string binariesProject = Path.Combine(path1: binariesFolder, path2: "Binaries.csproj");
        string objectsProject = Path.Combine(path1: objectsFolder, path2: "Objects.Tests.csproj");
        string dottedProject = Path.Combine(path1: dottedFolder, path2: "Test.Project.csproj");

        // Sort order: alphabetical by file name, ascending, case-insensitive
        await WriteFilesAsync(
            [binariesProject, objectsProject, dottedProject, solution],
            cancellationToken: cancellationToken
        );

        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: this.TempFolder,
            cancellationToken: cancellationToken
        );

        // Sort order: as returned by FindAsync
        Assert.Equal([solution], actual: result.Solutions);

        // Sort order: ordinal by path, matching the ordered actual list
        Assert.Equal(
            expected: [binariesProject, objectsProject, dottedProject],
            actual: result.Projects.Order(StringComparer.Ordinal),
            comparer: StringComparer.Ordinal
        );
    }

    [Fact]
    public async Task ShouldFindFilesWhenBaseFolderIsInsideIgnoredFolderAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string repoFolder = Path.Combine(path1: this.TempFolder, path2: ".claude", path3: "worktrees", path4: "copy");
        string baseFolder = Path.Combine(path1: repoFolder, path2: "src");
        Directory.CreateDirectory(baseFolder);

        string solution = Path.Combine(path1: baseFolder, path2: "Test.sln");
        string project = Path.Combine(path1: baseFolder, path2: "Test.csproj");

        // Sort order: alphabetical by file name, ascending, case-insensitive
        await WriteFilesAsync([project, solution], cancellationToken: cancellationToken);

        DotNetFiles result = await this._dotNetFilesDetector.FindAsync(
            baseFolder: repoFolder,
            cancellationToken: cancellationToken
        );

        // Sort order (both lists): as returned by FindAsync
        Assert.Equal([solution], actual: result.Solutions);
        Assert.Equal([project], actual: result.Projects);
    }

    private static async Task WriteFilesAsync(string[] files, CancellationToken cancellationToken)
    {
        foreach (string file in files)
        {
            await File.WriteAllTextAsync(path: file, contents: "Content", cancellationToken: cancellationToken);
        }
    }
}
