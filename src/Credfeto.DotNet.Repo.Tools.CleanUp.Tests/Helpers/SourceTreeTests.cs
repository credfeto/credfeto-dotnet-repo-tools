using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.CleanUp.Helpers;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.CleanUp.Tests.Helpers;

public sealed class SourceTreeTests : LoggingFolderCleanupTestBase
{
    public SourceTreeTests(ITestOutputHelper output)
        : base(output) { }

    private async Task<string> CreateFileAsync(params string[] relativePath)
    {
        // Sort order: path segments, root first
        string fullPath = Path.Combine([this.TempFolder, .. relativePath]);
        string? directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(
            path: fullPath,
            contents: string.Empty,
            cancellationToken: this.CancellationToken()
        );

        return fullPath;
    }

    private IReadOnlyList<string> Enumerate(params string[] searchPatterns)
    {
        // Sort order: ordinal by path, so assertions do not depend on file system enumeration order
        return
        [
            .. SourceTree
                .EnumerateFiles(directory: this.TempFolder, searchPatterns: searchPatterns)
                .Order(StringComparer.Ordinal),
        ];
    }

    [Fact]
    public async Task EnumerateFilesShouldSkipGitBinAndObjFoldersAsync()
    {
        string included = await this.CreateFileAsync("src", "Foo.cs");
        await this.CreateFileAsync(".git", "objects", "Foo.cs");
        await this.CreateFileAsync("bin", "Debug", "Foo.cs");
        await this.CreateFileAsync("src", "obj", "Debug", "Foo.cs");

        IReadOnlyList<string> files = this.Enumerate("*.cs");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [included], actual: files);
    }

    [Fact]
    public async Task EnumerateFilesShouldSkipGitBinAndObjFoldersIgnoringCaseAsync()
    {
        string included = await this.CreateFileAsync("src", "Foo.cs");
        await this.CreateFileAsync(".GIT", "objects", "Foo.cs");
        await this.CreateFileAsync("Bin", "Debug", "Foo.cs");
        await this.CreateFileAsync("src", "OBJ", "Debug", "Foo.cs");

        IReadOnlyList<string> files = this.Enumerate("*.cs");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [included], actual: files);
    }

    [Fact]
    public async Task EnumerateFilesShouldReturnOnlyFilesMatchingAnyPatternAsync()
    {
        string project = await this.CreateFileAsync("src", "Foo.csproj");
        string source = await this.CreateFileAsync("src", "Foo.cs");
        await this.CreateFileAsync("src", "readme.txt");

        // Sort order: alphabetical, ascending, case-insensitive
        IReadOnlyList<string> files = this.Enumerate("*.cs", "*.csproj");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [source, project], actual: files);
    }

    [Fact]
    public async Task EnumerateFilesShouldMatchPatternsIgnoringCaseAsync()
    {
        string upper = await this.CreateFileAsync("Schema.SQL");

        IReadOnlyList<string> files = this.Enumerate("*.sql");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [upper], actual: files);
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".config")]
    [InlineData(".github")]
    [InlineData(".vs")]
    [InlineData("node_modules")]
    [InlineData("Node_Modules")]
    public async Task EnumerateFilesShouldSkipDotPrefixedAndNodeModulesFoldersAsync(string folderName)
    {
        string included = await this.CreateFileAsync("src", "Foo.cs");
        await this.CreateFileAsync(folderName, "Foo.cs");
        await this.CreateFileAsync("src", folderName, "Nested", "Foo.cs");

        IReadOnlyList<string> files = this.Enumerate("*.cs");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [included], actual: files);
    }

    [Fact]
    public async Task EnumerateFilesShouldSkipWorktreeCopiesUnderDotClaudeAsync()
    {
        string included = await this.CreateFileAsync("src", "Foo.cs");
        await this.CreateFileAsync(".claude", "worktrees", "feature", "src", "Foo.cs");

        IReadOnlyList<string> files = this.Enumerate("*.cs");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [included], actual: files);
    }

    [Fact]
    public async Task EnumerateFilesShouldIncludeDotPrefixedFilesAsync()
    {
        string hidden = await this.CreateFileAsync("src", ".Foo.cs");

        IReadOnlyList<string> files = this.Enumerate("*.cs");

        // Sort order: ordinal by path, as returned by Enumerate
        Assert.Equal(expected: [hidden], actual: files);
    }

    [Fact]
    public async Task EnumerateFilesShouldEnumerateDotPrefixedStartingDirectoryAsync()
    {
        string included = await this.CreateFileAsync(".config", "Foo.cs");
        string startingDirectory = Path.Combine(path1: this.TempFolder, path2: ".config");

        // Sort order: file system enumeration order, searching for one pattern
        IReadOnlyList<string> files =
        [
            .. SourceTree.EnumerateFiles(directory: startingDirectory, searchPatterns: ["*.cs"]),
        ];

        // Sort order: file system enumeration order, as returned by EnumerateFiles
        Assert.Equal(expected: [included], actual: files);
    }
}
