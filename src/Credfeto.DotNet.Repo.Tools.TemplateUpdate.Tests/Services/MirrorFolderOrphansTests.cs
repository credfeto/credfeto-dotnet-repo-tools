using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

public sealed class MirrorFolderOrphansTests : TestBase, IDisposable
{
    private const string MIRROR_FOLDER = "ai";

    private readonly string _repoFolder;
    private readonly string _templateFolder;
    private readonly string _tempFolder;

    public MirrorFolderOrphansTests()
    {
        this._tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        this._templateFolder = Path.Combine(this._tempFolder, "template");
        this._repoFolder = Path.Combine(this._tempFolder, "repo");
        Directory.CreateDirectory(this._templateFolder);
        Directory.CreateDirectory(this._repoFolder);
    }

    public void Dispose()
    {
        if (Directory.Exists(this._tempFolder))
        {
            Directory.Delete(path: this._tempFolder, recursive: true);
        }
    }

    private Task WriteFileAsync(string baseFolder, string relativePath)
    {
        string fullPath = Path.Combine(baseFolder, relativePath);
        string? parent = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(parent))
        {
            Directory.CreateDirectory(parent);
        }

        return File.WriteAllTextAsync(
            path: fullPath,
            contents: relativePath,
            cancellationToken: this.CancellationToken()
        );
    }

    private Task WriteTemplateFileAsync(string relativePath)
    {
        return this.WriteFileAsync(baseFolder: this._templateFolder, relativePath: relativePath);
    }

    private Task WriteRepoFileAsync(string relativePath)
    {
        return this.WriteFileAsync(baseFolder: this._repoFolder, relativePath: relativePath);
    }

    private bool RepoFileExists(string relativePath)
    {
        return File.Exists(Path.Combine(this._repoFolder, relativePath));
    }

    private IReadOnlyList<string> FindOrphans()
    {
        return MirrorFolderOrphans.Find(
            templateFolder: this._templateFolder,
            repoFolder: this._repoFolder,
            folderPath: MIRROR_FOLDER
        );
    }

    [Fact]
    public async Task FileMissingFromTemplateIsAnOrphan()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/orphan.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        // Sort order: ordinal, as returned by Find
        Assert.Equal(expected: ["ai/orphan.md"], actual: orphans);
    }

    [Fact]
    public async Task FileInTemplateIsNotAnOrphan()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteTemplateFileAsync("ai/sub/also-kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/sub/also-kept.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        Assert.Empty(orphans);
    }

    [Fact]
    public async Task OrphansAreReturnedInOrdinalOrder()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/b.md");
        await this.WriteRepoFileAsync("ai/a.md");
        await this.WriteRepoFileAsync("ai/Z.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        // Sort order: ordinal, as returned by Find
        Assert.Equal(expected: ["ai/Z.md", "ai/a.md", "ai/b.md"], actual: orphans);
    }

    [Fact]
    public async Task NestedOrphanIsDeletedAndEmptyFoldersRemoved()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/old/deeper/orphan.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        // Sort order: ordinal, as returned by Find
        Assert.Equal(expected: ["ai/old/deeper/orphan.md"], actual: orphans);

        MirrorFolderOrphans.Delete(repoFolder: this._repoFolder, files: orphans);

        Assert.False(this.RepoFileExists("ai/old/deeper/orphan.md"), userMessage: "Orphan should have been deleted");
        Assert.False(
            Directory.Exists(Path.Combine(this._repoFolder, "ai", "old")),
            userMessage: "Empty folders left behind should have been removed"
        );
        Assert.True(this.RepoFileExists("ai/kept.md"), userMessage: "Template file should be kept");
    }

    [Fact]
    public async Task DeleteKeepsFoldersThatAreNotEmpty()
    {
        await this.WriteRepoFileAsync("ai/old/orphan.md");
        await this.WriteRepoFileAsync("ai/old/other.md");

        // Sort order: alphabetical, ascending, case-insensitive
        MirrorFolderOrphans.Delete(repoFolder: this._repoFolder, files: ["ai/old/orphan.md"]);

        Assert.False(this.RepoFileExists("ai/old/orphan.md"), userMessage: "Orphan should have been deleted");
        Assert.True(this.RepoFileExists("ai/old/other.md"), userMessage: "Sibling file should be kept");
    }

    [Fact]
    public async Task DeleteRefusesPathOutsideRepository()
    {
        await this.WriteFileAsync(baseFolder: this._tempFolder, relativePath: "outside.md");

        Assert.Throws<ArgumentException>(() =>
            // Sort order: alphabetical, ascending, case-insensitive
            MirrorFolderOrphans.Delete(repoFolder: this._repoFolder, files: ["../outside.md"])
        );

        Assert.True(
            File.Exists(Path.Combine(this._tempFolder, "outside.md")),
            userMessage: "File outside the repository should not be deleted"
        );
    }

    [Fact]
    public async Task AiLocalIsNeverAnOrphan()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/local/index.md");
        await this.WriteRepoFileAsync("ai/local/nested/rules.md");
        await this.WriteRepoFileAsync("ai/localised.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        // Sort order: ordinal, as returned by Find
        Assert.Equal(expected: ["ai/localised.md"], actual: orphans);
    }

    [Fact]
    public async Task GitFolderIsNeverAnOrphan()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/.git/config");
        await this.WriteRepoFileAsync("ai/.gitkeep");

        IReadOnlyList<string> orphans = this.FindOrphans();

        // Sort order: ordinal, as returned by Find
        Assert.Equal(expected: ["ai/.gitkeep"], actual: orphans);
    }

    [Fact]
    public async Task MissingTemplateFolderFindsNothing()
    {
        await this.WriteRepoFileAsync("ai/orphan.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        Assert.Empty(orphans);
    }

    [Fact]
    public async Task EmptyTemplateFolderFindsNothing()
    {
        Directory.CreateDirectory(Path.Combine(this._templateFolder, MIRROR_FOLDER, "empty"));
        await this.WriteRepoFileAsync("ai/orphan.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        Assert.Empty(orphans);
    }

    [Fact]
    public async Task MissingRepoFolderFindsNothing()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("other/orphan.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        Assert.Empty(orphans);
    }

    [Fact]
    public async Task FilesOutsideTheMirrorFolderAreNotOrphans()
    {
        await this.WriteTemplateFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai/kept.md");
        await this.WriteRepoFileAsync("ai-other/x.md");
        await this.WriteRepoFileAsync("README.md");

        IReadOnlyList<string> orphans = this.FindOrphans();

        Assert.Empty(orphans);
    }
}
