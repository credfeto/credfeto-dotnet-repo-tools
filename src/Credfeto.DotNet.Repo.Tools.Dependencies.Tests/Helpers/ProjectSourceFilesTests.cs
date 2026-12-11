using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Dependencies.Helpers;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Dependencies.Tests.Helpers;

public sealed class ProjectSourceFilesTests : TestBase, IDisposable
{
    private readonly string _projectFolder;

    public ProjectSourceFilesTests()
    {
        this._projectFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(this._projectFolder);
    }

    public void Dispose()
    {
        if (Directory.Exists(this._projectFolder))
        {
            Directory.Delete(path: this._projectFolder, recursive: true);
        }
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData(".claude")]
    [InlineData(".vs")]
    [InlineData("bin")]
    [InlineData("Bin")]
    [InlineData("node_modules")]
    [InlineData("Node_Modules")]
    [InlineData("obj")]
    [InlineData("OBJ")]
    public void IsInIgnoredFolderShouldBeTrueForFileDirectlyInIgnoredFolder(string folderName)
    {
        string file = Path.Combine(this._projectFolder, folderName, "Generated.cs");

        Assert.True(
            ProjectSourceFiles.IsInIgnoredFolder(projectFolder: this._projectFolder, file: file),
            userMessage: "File directly in an ignored folder should be treated as ignored"
        );
    }

    [Theory]
    // Sort order: alphabetical by first, then second, then third argument, ascending, case-insensitive
    [InlineData("bin", "Debug", "net10.0")]
    [InlineData("obj", "Release", "net10.0")]
    [InlineData("Sub", "Deeper", "bin")]
    [InlineData("Sub", "obj", "Debug")]
    public void IsInIgnoredFolderShouldBeTrueForFileNestedUnderIgnoredFolder(string first, string second, string third)
    {
        string file = Path.Combine(this._projectFolder, first, second, third, "Generated.cs");

        Assert.True(
            ProjectSourceFiles.IsInIgnoredFolder(projectFolder: this._projectFolder, file: file),
            userMessage: "File nested under an ignored folder should be treated as ignored"
        );
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData("bin.cs")]
    [InlineData("obj.cs")]
    [InlineData("Program.cs")]
    public void IsInIgnoredFolderShouldBeFalseForFileInProjectRoot(string fileName)
    {
        string file = Path.Combine(this._projectFolder, fileName);

        Assert.False(
            ProjectSourceFiles.IsInIgnoredFolder(projectFolder: this._projectFolder, file: file),
            userMessage: "File in the project root should not be treated as ignored"
        );
    }

    [Theory]
    // Sort order: alphabetical, ascending, case-insensitive
    [InlineData("binary")]
    [InlineData("my.folder")]
    [InlineData("myobj")]
    [InlineData("node_modules_backup")]
    [InlineData("objects")]
    [InlineData("Services")]
    public void IsInIgnoredFolderShouldBeFalseForFolderMerelyContainingIgnoredName(string folderName)
    {
        string file = Path.Combine(this._projectFolder, folderName, "Code.cs");

        Assert.False(
            ProjectSourceFiles.IsInIgnoredFolder(projectFolder: this._projectFolder, file: file),
            userMessage: "Folder whose name only contains an ignored folder name should not be treated as ignored"
        );
    }

    [Fact]
    public void IsInIgnoredFolderShouldIgnoreIgnoredNamesAboveProjectFolder()
    {
        string projectFolder = Path.Combine(this._projectFolder, "bin", "obj", "Project");
        string file = Path.Combine(projectFolder, "Code.cs");

        Assert.False(
            ProjectSourceFiles.IsInIgnoredFolder(projectFolder: projectFolder, file: file),
            userMessage: "Folders above the project folder should not affect the ignored folder check"
        );
    }

    [Fact]
    public async Task FindShouldExcludeFilesUnderObjAndBinFoldersAsync()
    {
        string program = await this.CreateFileAsync("Program.cs");
        string nested = await this.CreateFileAsync("Services", "Service.cs");
        await this.CreateFileAsync("obj", "Debug", "net10.0", "AssemblyInfo.cs");
        await this.CreateFileAsync("bin", "Release", "Generated.cs");
        await this.CreateFileAsync("Sub", "OBJ", "Nested.cs");
        await this.CreateFileAsync("Readme.txt");

        IReadOnlyList<string> files = ProjectSourceFiles.Find(
            projectFolder: this._projectFolder,
            searchPattern: "*.cs"
        );

        Assert.Equal(expected: 2, actual: files.Count);
        Assert.Contains(expected: program, collection: files, comparer: StringComparer.Ordinal);
        Assert.Contains(expected: nested, collection: files, comparer: StringComparer.Ordinal);
    }

    [Fact]
    public async Task FindShouldExcludeFilesUnderNodeModulesAndDotPrefixedFoldersAsync()
    {
        string program = await this.CreateFileAsync("Program.cs");
        await this.CreateFileAsync("node_modules", "some-package", "Shim.cs");
        await this.CreateFileAsync("Sub", "Node_Modules", "Shim.cs");
        await this.CreateFileAsync(".claude", "worktrees", "feature", "Program.cs");

        IReadOnlyList<string> files = ProjectSourceFiles.Find(
            projectFolder: this._projectFolder,
            searchPattern: "*.cs"
        );

        // Sort order: file system enumeration order, as returned by Find
        Assert.Equal(expected: [program], actual: files);
    }

    [Fact]
    public async Task FindShouldReturnEmptyWhenOnlyBuildOutputMatchesAsync()
    {
        await this.CreateFileAsync("obj", "Views", "Index.cshtml");
        await this.CreateFileAsync("bin", "Pages", "Page.razor");

        Assert.Empty(ProjectSourceFiles.Find(projectFolder: this._projectFolder, searchPattern: "*.cshtml"));
        Assert.Empty(ProjectSourceFiles.Find(projectFolder: this._projectFolder, searchPattern: "*.razor"));
    }

    [Fact]
    public void FindShouldReturnEmptyWhenNoFilesMatch()
    {
        Assert.Empty(ProjectSourceFiles.Find(projectFolder: this._projectFolder, searchPattern: "*.cs"));
    }

    private async Task<string> CreateFileAsync(params string[] relativeParts)
    {
        // Sort order: path segments, root first
        string file = Path.Combine([this._projectFolder, .. relativeParts]);
        string? folder = Path.GetDirectoryName(file);

        if (!string.IsNullOrEmpty(folder))
        {
            Directory.CreateDirectory(folder);
        }

        await File.WriteAllTextAsync(path: file, contents: string.Empty, cancellationToken: this.CancellationToken());

        return file;
    }
}
