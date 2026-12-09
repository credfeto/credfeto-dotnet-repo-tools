using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.ChangeLog;
using Credfeto.ChangeLog.Exceptions;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.DotNet.Interfaces;
using Credfeto.DotNet.Repo.Tools.Git.Interfaces;
using Credfeto.DotNet.Repo.Tools.Git.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.Models;
using Credfeto.DotNet.Repo.Tools.Models.Packages;
using Credfeto.DotNet.Repo.Tools.Packages.Interfaces;
using Credfeto.DotNet.Repo.Tools.Release.Interfaces;
using Credfeto.DotNet.Repo.Tools.Release.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Exceptions;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Interfaces;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Models;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services.LoggingExtensions;
using Credfeto.DotNet.Repo.Tracking.Interfaces;
using Microsoft.Extensions.Logging;
using NuGet.Versioning;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;

public sealed class BulkTemplateUpdater : IBulkTemplateUpdater
{
    private const string CHANGELOG_ENTRY_TYPE = "Changed";

    private const string DOT_GITHUB_DIR = ".github";

    private static readonly BuildSettings NoBuildSettings = new(
        PublishableProjects: [],
        PackableProjects: [],
        Framework: null
    );
    private readonly IBulkPackageConfigLoader _bulkPackageConfigLoader;
    private readonly ChangeLogLanguage _changeLogLanguage;
    private readonly IChangeLogDetector _changeLogDetector;
    private readonly IChangeLogUpdater _changeLogUpdater;
    private readonly IDependaBotConfigBuilder _dependaBotConfigBuilder;
    private readonly IDotNetBuild _dotNetBuild;

    private readonly IDotNetFilesDetector _dotNetFilesDetector;
    private readonly IDotNetSolutionCheck _dotNetSolutionCheck;
    private readonly IDotNetVersion _dotNetVersion;
    private readonly IFileUpdater _fileUpdater;
    private readonly IGitRepositoryFactory _gitRepositoryFactory;
    private readonly IGlobalJson _globalJson;
    private readonly ILabelsBuilder _labelsBuilder;
    private readonly ILogger<BulkTemplateUpdater> _logger;

    private readonly IReleaseConfigLoader _releaseConfigLoader;
    private readonly IReleaseGeneration _releaseGeneration;
    private readonly ITemplateConfigLoader _templateConfigLoader;
    private readonly ITrackingCache _trackingCache;
    private readonly ITrackingHashGenerator _trackingHashGenerator;

    public BulkTemplateUpdater(
        ITrackingCache trackingCache,
        ITrackingHashGenerator trackingHashGenerator,
        IGlobalJson globalJson,
        IDotNetFilesDetector dotNetFilesDetector,
        IDotNetVersion dotNetVersion,
        IDotNetSolutionCheck dotNetSolutionCheck,
        IDotNetBuild dotNetBuild,
        IReleaseConfigLoader releaseConfigLoader,
        IReleaseGeneration releaseGeneration,
        IGitRepositoryFactory gitRepositoryFactory,
        IBulkPackageConfigLoader bulkPackageConfigLoader,
        IFileUpdater fileUpdater,
        IDependaBotConfigBuilder dependaBotConfigBuilder,
        ILabelsBuilder labelsBuilder,
        ITemplateConfigLoader templateConfigLoader,
        IChangeLogDetector changeLogDetector,
        IChangeLogUpdater changeLogUpdater,
        IChangeLogLanguageFactory changeLogLanguageFactory,
        ILogger<BulkTemplateUpdater> logger
    )
    {
        this._trackingCache = trackingCache;
        this._trackingHashGenerator = trackingHashGenerator;
        this._globalJson = globalJson;
        this._dotNetFilesDetector = dotNetFilesDetector;
        this._dotNetVersion = dotNetVersion;
        this._dotNetSolutionCheck = dotNetSolutionCheck;
        this._dotNetBuild = dotNetBuild;
        this._releaseConfigLoader = releaseConfigLoader;
        this._releaseGeneration = releaseGeneration;
        this._gitRepositoryFactory = gitRepositoryFactory;
        this._bulkPackageConfigLoader = bulkPackageConfigLoader;
        this._fileUpdater = fileUpdater;
        this._dependaBotConfigBuilder = dependaBotConfigBuilder;
        this._labelsBuilder = labelsBuilder;
        this._templateConfigLoader = templateConfigLoader;
        this._changeLogDetector = changeLogDetector;
        this._changeLogUpdater = changeLogUpdater;
        this._changeLogLanguage = changeLogLanguageFactory.Get(ChangeLogLanguageFactory.English);
        this._logger = logger;
    }

    // Credfeto.ChangeLog's detector determines the target repository from the process's current
    // directory, which does not fit a tool that processes many repositories within a single
    // process run. Scope the working directory to the target repo for the duration of the call;
    // safe only because repositories are processed sequentially, never in parallel.
    private bool TryFindChangeLog(string repoWorkingDirectory, [NotNullWhen(true)] out string? changeLogFileName)
    {
        string previousDirectory = Environment.CurrentDirectory;

        try
        {
            Environment.CurrentDirectory = repoWorkingDirectory;

            return this._changeLogDetector.TryFindChangeLog(out changeLogFileName);
        }
        finally
        {
            Environment.CurrentDirectory = previousDirectory;
        }
    }

    public async ValueTask BulkUpdateAsync(
        string templateRepository,
        string trackingFileName,
        string packagesFileName,
        string workFolder,
        string templateConfigFileName,
        string releaseConfigFileName,
        IReadOnlyList<string> repositories,
        CancellationToken cancellationToken
    )
    {
        await this.LoadTrackingCacheAsync(trackingFile: trackingFileName, cancellationToken: cancellationToken);

        IReadOnlyList<PackageUpdate> packages = await this._bulkPackageConfigLoader.LoadAsync(
            path: packagesFileName,
            cancellationToken: cancellationToken
        );

        using (
            IGitRepository templateRepo = await this._gitRepositoryFactory.OpenOrCloneAsync(
                workDir: workFolder,
                repoUrl: templateRepository,
                cancellationToken: cancellationToken
            )
        )
        {
            TemplateUpdateContext updateContext = await this.BuildUpdateContextAsync(
                templateRepo: templateRepo,
                workFolder: workFolder,
                trackingFileName: trackingFileName,
                templateConfigFileName: templateConfigFileName,
                releaseConfigFileName: releaseConfigFileName,
                cancellationToken: cancellationToken
            );

            try
            {
                await this.UpdateRepositoriesAsync(
                    updateContext: updateContext,
                    repositories: repositories,
                    packages: packages,
                    cancellationToken: cancellationToken
                );
            }
            finally
            {
                await this.TrySaveTrackingCacheAsync(trackingFileName);
            }
        }
    }

    private async ValueTask UpdateRepositoriesAsync(
        TemplateUpdateContext updateContext,
        IReadOnlyList<string> repositories,
        IReadOnlyList<PackageUpdate> packages,
        CancellationToken cancellationToken
    )
    {
        try
        {
            foreach (string repo in repositories)
            {
                try
                {
                    await this.UpdateRepositoryAsync(
                        updateContext: updateContext,
                        packages: packages,
                        repo: repo,
                        cancellationToken: cancellationToken
                    );
                }
                catch (SolutionCheckFailedException exception)
                {
                    this._logger.LogSolutionCheckFailed(exception: exception);
                }
                catch (DotNetBuildErrorException exception)
                {
                    this._logger.LogBuildFailedOnRepoCheck(exception: exception);
                }
                catch (ReleaseTooOldException exception)
                {
                    this._logger.LogBuildFailedOnCreateRelease(message: exception.Message, exception: exception);
                }
                catch (GitRepositoryLockedException exception)
                {
                    this._logger.LogRepoLocked(repo, exception.Message, exception: exception);
                }
                catch (Exception exception)
                    when (exception is not ReleaseCreatedException and not OperationCanceledException)
                {
                    this._logger.LogRepoUpdateFailed(repo, exception.Message, exception: exception);
                }
                finally
                {
                    await this.TrySaveTrackingCacheAsync(updateContext.TrackingFileName);
                }
            }
        }
        catch (ReleaseCreatedException exception)
        {
            this._logger.LogReleaseCreatedAbortingRun(exception: exception);
            this._logger.LogReleaseCreated(message: exception.Message, exception: exception);
        }
    }

    private async ValueTask UpdateRepositoryAsync(
        TemplateUpdateContext updateContext,
        IReadOnlyList<PackageUpdate> packages,
        string repo,
        CancellationToken cancellationToken
    )
    {
        this._logger.LogProcessingRepo(repo);

        using (
            IGitRepository repository = await this._gitRepositoryFactory.OpenOrCloneAsync(
                workDir: updateContext.WorkFolder,
                repoUrl: repo,
                cancellationToken: cancellationToken
            )
        )
        {
            // Cleanup runs before anything else so that a failure or early exit in a later step
            // (including a missing changelog) can never leave an obsolete file in place.
            await this.RemoveOldFilesAsync(
                updateContext: updateContext,
                repository: repository,
                cancellationToken: cancellationToken
            );

            if (!this.TryFindChangeLog(repository.Active.Info.WorkingDirectory, out string? changeLogFileName))
            {
                this._logger.LogNoChangelogFound();
                await this.UpdateTrackingHashAsync(
                    repoContext: new(Repository: repository, ChangeLogFileName: "?"),
                    updateContext: updateContext,
                    cancellationToken: cancellationToken
                );

                return;
            }

            RepoContext repoContext = new(Repository: repository, ChangeLogFileName: changeLogFileName);

            await this.ProcessRepoUpdatesAsync(
                updateContext: updateContext,
                repoContext: repoContext,
                packages: packages,
                cancellationToken: cancellationToken
            );
        }
    }

    private async ValueTask UpdateTrackingHashAsync(
        RepoContext repoContext,
        TemplateUpdateContext updateContext,
        CancellationToken cancellationToken
    )
    {
        string trackingHash = await this._trackingHashGenerator.GenerateTrackingHashAsync(
            repoContext: repoContext,
            cancellationToken: cancellationToken
        );

        await this._trackingCache.UpdateTrackingAsync(
            repoContext: repoContext,
            updateContext: updateContext,
            value: trackingHash,
            cancellationToken: cancellationToken
        );
    }

    private async ValueTask ProcessRepoUpdatesAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        IReadOnlyList<PackageUpdate> packages,
        CancellationToken cancellationToken
    )
    {
        DotNetFiles dotNetFiles = await this._dotNetFilesDetector.FindAsync(
            baseFolder: repoContext.WorkingDirectory,
            cancellationToken: cancellationToken
        );

        int totalUpdates = await this.UpdateStandardFilesAsync(
            updateContext: updateContext,
            repoContext: repoContext,
            dotNetFiles: dotNetFiles,
            packages: packages,
            cancellationToken: cancellationToken
        );

        if (
            await this.UpdateLabelAsync(
                updateContext: updateContext,
                repoContext: repoContext,
                projects: dotNetFiles.Projects,
                cancellationToken: cancellationToken
            )
        )
        {
            ++totalUpdates;
        }

        if (dotNetFiles.HasSolutions)
        {
            await this.UpdateDotNetAsync(
                updateContext: updateContext,
                repoContext: repoContext,
                packages: packages,
                dotNetFiles: dotNetFiles,
                totalUpdates: totalUpdates,
                cancellationToken: cancellationToken
            );
        }
        else
        {
            await this.UpdateRepoWithoutSolutionAsync(
                updateContext: updateContext,
                repoContext: repoContext,
                dotNetFiles: dotNetFiles,
                cancellationToken: cancellationToken
            );
        }
    }

    private async ValueTask UpdateRepoWithoutSolutionAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        DotNetFiles dotNetFiles,
        CancellationToken cancellationToken
    )
    {
        this._logger.LogNoDotNetFilesFound();

        bool globalJsonChanged = await this.UpdateGlobalJsonWithoutSolutionAsync(
            updateContext: updateContext,
            repoContext: repoContext,
            dotNetFiles: dotNetFiles,
            cancellationToken: cancellationToken
        );

        if (!globalJsonChanged)
        {
            await this.UpdateTrackingHashAsync(
                repoContext: repoContext,
                updateContext: updateContext,
                cancellationToken: cancellationToken
            );
        }
    }

    // Non-.NET repositories can still pin an SDK in src/global.json for the dotnet tools their CI runs.
    private async ValueTask<bool> UpdateGlobalJsonWithoutSolutionAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        DotNetFiles dotNetFiles,
        CancellationToken cancellationToken
    )
    {
        string sourceDirectory = Path.Combine(path1: repoContext.WorkingDirectory, path2: "src");

        if (!File.Exists(Path.Combine(path1: sourceDirectory, path2: "global.json")))
        {
            return false;
        }

        return await this.UpdateGlobalJsonAsync(
            repoContext: repoContext,
            updateContext: updateContext,
            dotNetFiles: dotNetFiles with
            {
                SourceDirectory = sourceDirectory,
            },
            buildSettings: NoBuildSettings,
            cancellationToken: cancellationToken
        );
    }

    private async ValueTask RemoveOldFilesAsync(
        TemplateUpdateContext updateContext,
        IGitRepository repository,
        CancellationToken cancellationToken
    )
    {
        foreach ((string fileName, string prefix) in updateContext.TemplateConfig.Cleanup.Files)
        {
            string repoFile = Path.Combine(path1: repository.WorkingDirectory, path2: fileName);

            if (File.Exists(repoFile))
            {
                File.Delete(repoFile);
                await repository.CommitAsync($"Removed: {prefix}", cancellationToken: cancellationToken);
                await repository.PushAsync(cancellationToken: cancellationToken);
                await repository.ResetToDefaultBranchAsync(
                    upstream: GitConstants.Upstream,
                    cancellationToken: cancellationToken
                );

                this._logger.LogRemovedCleanupFile(clonePath: repository.ClonePath, fileName: fileName);
            }
        }
    }

    private async ValueTask<int> UpdateStandardFilesAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        DotNetFiles dotNetFiles,
        IReadOnlyList<PackageUpdate> packages,
        CancellationToken cancellationToken
    )
    {
        FileContext fileContext = new(UpdateContext: updateContext, RepoContext: repoContext);

        int changes = 0;
        IEnumerable<CopyInstruction> filesToUpdate = GetStandardFilesToUpdate(fileContext);

        changes += await this.MakeCopyInstructionChangesAsync(
            repoContext: repoContext,
            filesToUpdate: filesToUpdate,
            cancellationToken: cancellationToken
        );

        changes += await this.RemoveMirrorFolderOrphansAsync(
            updateContext: updateContext,
            repoContext: repoContext,
            cancellationToken: cancellationToken
        );

        changes += await this.UpdatePartialFilesAsync(fileContext: fileContext, cancellationToken: cancellationToken);

        if (
            await this.UpdateDependabotConfigAsync(
                updateContext: updateContext,
                repoContext: repoContext,
                dotNetFiles: dotNetFiles,
                packages: packages,
                cancellationToken: cancellationToken
            )
        )
        {
            ++changes;
        }

        return changes;
    }

    private async ValueTask<int> RemoveMirrorFolderOrphansAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        CancellationToken cancellationToken
    )
    {
        int changes = 0;

        foreach ((string folderPath, string prefix) in updateContext.TemplateConfig.General.MirrorFolders)
        {
            IReadOnlyList<string> orphans = MirrorFolderOrphans.Find(
                templateFolder: updateContext.TemplateFolder,
                repoFolder: repoContext.WorkingDirectory,
                folderPath: folderPath
            );

            if (orphans.Count == 0)
            {
                continue;
            }

            MirrorFolderOrphans.Delete(repoFolder: repoContext.WorkingDirectory, files: orphans);

            foreach (string orphan in orphans)
            {
                this._logger.LogRemovedMirrorFolderOrphan(
                    clonePath: repoContext.ClonePath,
                    folderPath: folderPath,
                    fileName: orphan
                );
            }

            await repoContext.Repository.CommitAsync(
                message: $"[{prefix}] Removed {string.Join(separator: ", ", values: orphans)}",
                cancellationToken: cancellationToken
            );
            await repoContext.Repository.PushAsync(cancellationToken: cancellationToken);

            ++changes;
        }

        return changes;
    }

    private async ValueTask<int> MakeCopyInstructionChangesAsync(
        RepoContext repoContext,
        IEnumerable<CopyInstruction> filesToUpdate,
        CancellationToken cancellationToken
    )
    {
        int changes = 0;

        foreach (CopyInstruction copyInstruction in filesToUpdate)
        {
            bool changed = await this._fileUpdater.UpdateFileAsync(
                repoContext: repoContext,
                copyInstruction: copyInstruction,
                changelogUpdate: NoChangeLogUpdateAsync,
                cancellationToken: cancellationToken
            );

            if (changed)
            {
                ++changes;
                await repoContext.Repository.PushAsync(cancellationToken);
            }
        }

        return changes;
    }

    private async ValueTask<bool> UpdateDependabotConfigAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        DotNetFiles dotNetFiles,
        IReadOnlyList<PackageUpdate> packages,
        CancellationToken cancellationToken
    )
    {
        if (!updateContext.TemplateConfig.GitHub.Dependabot.Generate)
        {
            return false;
        }

        string dependabotConfig = Path.Combine(
            path1: repoContext.WorkingDirectory,
            path2: DOT_GITHUB_DIR,
            path3: "dependabot.yml"
        );

        string newConfig = await this._dependaBotConfigBuilder.BuildDependabotConfigAsync(
            repoContext: repoContext,
            templateFolder: updateContext.TemplateFolder,
            dotNetFiles: dotNetFiles,
            packages: packages,
            cancellationToken: cancellationToken
        );

        bool writeNewConfig = await HasFileContentChangedAsync(
            fileName: dependabotConfig,
            expectedContent: newConfig,
            cancellationToken: cancellationToken
        );

        if (!writeNewConfig)
        {
            return false;
        }

        await File.WriteAllTextAsync(path: dependabotConfig, contents: newConfig, cancellationToken: cancellationToken);
        await repoContext.Repository.CommitAsync(
            message: "[Dependabot] Updated configuration",
            cancellationToken: cancellationToken
        );
        await repoContext.Repository.PushAsync(cancellationToken);

        return true;
    }

    private static ValueTask NoChangeLogUpdateAsync(CancellationToken cancellationToken)
    {
        // nothing to do here
        return ValueTask.CompletedTask;
    }

    private static IEnumerable<CopyInstruction> GetStandardFilesToUpdate(in FileContext fileContext)
    {
        TemplateConfig templateConfig = fileContext.UpdateContext.TemplateConfig;

        List<CopyInstruction> copyInstructions = [];

        foreach ((string fileName, string context) in templateConfig.General.Files)
        {
            copyInstructions.Add(fileContext.MakeFile(fileName: fileName, prefix: context));
        }

        copyInstructions.AddRange(GetGitHubFilesToUpdate(fileContext: fileContext, templateConfig: templateConfig));

        foreach ((string folderPath, string context) in templateConfig.General.MirrorFolders)
        {
            string sourceFolderFullPath = Path.GetFullPath(
                Path.Combine(fileContext.UpdateContext.TemplateFolder, folderPath)
            );
            copyInstructions.AddRange(
                IncludeFilesInSource(
                    fileContext: fileContext,
                    sourceFolder: sourceFolderFullPath,
                    prefix: context,
                    search: "*"
                )
            );
        }

        return copyInstructions;
    }

    private static IEnumerable<CopyInstruction> GetGitHubFilesToUpdate(
        in FileContext fileContext,
        TemplateConfig templateConfig
    )
    {
        List<CopyInstruction> copyInstructions = [];

        copyInstructions.AddRange(
            GetIssueAndPullRequestTemplateFiles(fileContext: fileContext, templateConfig: templateConfig)
        );
        copyInstructions.AddRange(GetActionsAndLinterFiles(fileContext: fileContext, templateConfig: templateConfig));

        foreach ((string fileName, string context) in templateConfig.GitHub.Files)
        {
            copyInstructions.Add(
                fileContext.MakeFile(
                    string.Join(separator: Path.DirectorySeparatorChar, DOT_GITHUB_DIR, fileName),
                    prefix: context
                )
            );
        }

        return copyInstructions;
    }

    private static IEnumerable<CopyInstruction> GetIssueAndPullRequestTemplateFiles(
        in FileContext fileContext,
        TemplateConfig templateConfig
    )
    {
        List<CopyInstruction> copyInstructions = [];

        if (templateConfig.GitHub.IssueTemplates)
        {
            string issueTemplates = Path.Combine(
                path1: fileContext.UpdateContext.TemplateFolder,
                path2: DOT_GITHUB_DIR,
                path3: "ISSUE_TEMPLATE"
            );

            copyInstructions.AddRange(
                IncludeFilesInSource(
                    fileContext: fileContext,
                    sourceFolder: issueTemplates,
                    prefix: "Config",
                    search: "*"
                )
            );
        }

        if (templateConfig.GitHub.PullRequestTemplates)
        {
            copyInstructions.Add(
                fileContext.MakeFile(
                    string.Join(separator: Path.DirectorySeparatorChar, DOT_GITHUB_DIR, "PULL_REQUEST_TEMPLATE.md"),
                    prefix: "Config"
                )
            );
        }

        return copyInstructions;
    }

    private static IEnumerable<CopyInstruction> GetActionsAndLinterFiles(
        in FileContext fileContext,
        TemplateConfig templateConfig
    )
    {
        List<CopyInstruction> copyInstructions = [];

        if (templateConfig.GitHub.Actions)
        {
            string actions = Path.Combine(
                path1: fileContext.UpdateContext.TemplateFolder,
                path2: DOT_GITHUB_DIR,
                path3: "actions"
            );
            string workflows = Path.Combine(
                path1: fileContext.UpdateContext.TemplateFolder,
                path2: DOT_GITHUB_DIR,
                path3: "workflows"
            );
            Func<byte[], (byte[] bytes, bool changed)> rewriteRunsOn = ShouldUseGitHubHostedRunners(fileContext);

            copyInstructions.AddRange(
                IncludeFilesInSource(
                    fileContext: fileContext,
                    sourceFolder: actions,
                    prefix: "Actions",
                    search: "action.yml"
                )
            );
            copyInstructions.AddRange(
                IncludeFilesInSource(
                    fileContext: fileContext,
                    sourceFolder: workflows,
                    search: "*.yml",
                    prefix: "Actions",
                    apply: rewriteRunsOn
                )
            );
        }

        if (templateConfig.GitHub.Linters)
        {
            string linters = Path.Combine(
                path1: fileContext.UpdateContext.TemplateFolder,
                path2: DOT_GITHUB_DIR,
                path3: "linters"
            );

            copyInstructions.AddRange(
                IncludeFilesInSource(fileContext: fileContext, sourceFolder: linters, prefix: "Linters", search: "*")
            );
        }

        return copyInstructions;
    }

    private static Func<byte[], (byte[] bytes, bool changed)> ShouldUseGitHubHostedRunners(in FileContext fileContext)
    {
        return fileContext.RepoContext.ClonePath.Contains(value: "credfeto", comparisonType: StringComparison.Ordinal)
            ? ConvertFromSelfHostedRunnerToGitHubHostedRunner
            : NoChange;
    }

    private static (byte[] bytes, bool changed) ConvertFromSelfHostedRunnerToGitHubHostedRunner(byte[] source)
    {
        StringBuilder stringBuilder = new(Encoding.UTF8.GetString(source));

        const string ubuntuLatest = "runs-on: ubuntu-latest";

        stringBuilder = stringBuilder
            .Replace(oldValue: "runs-on: [self-hosted, linux]", newValue: ubuntuLatest)
            .Replace(oldValue: "runs-on: [self-hosted, linux, build]", newValue: ubuntuLatest)
            .Replace(oldValue: "runs-on: [self-hosted, linux, deploy]", newValue: ubuntuLatest);

        byte[] target = Encoding.UTF8.GetBytes(stringBuilder.ToString());

        if (source.SequenceEqual(target))
        {
            return (source, false);
        }

        return (target, true);
    }

    private static IEnumerable<CopyInstruction> IncludeFilesInSource(
        in FileContext fileContext,
        string sourceFolder,
        string prefix,
        string search
    )
    {
        return IncludeFilesInSource(
            fileContext: fileContext,
            sourceFolder: sourceFolder,
            search: search,
            prefix: prefix,
            apply: NoChange
        );
    }

    private static IEnumerable<CopyInstruction> IncludeFilesInSource(
        FileContext fileContext,
        string sourceFolder,
        string search,
        string prefix,
        Func<byte[], (byte[] bytes, bool changed)> apply
    )
    {
        string sourceFolderName = Path.Combine(path1: fileContext.UpdateContext.TemplateFolder, path2: sourceFolder);

        string templateFolderFullPath = Path.GetFullPath(fileContext.UpdateContext.TemplateFolder);

        if (Directory.Exists(sourceFolderName))
        {
            return Directory
                .EnumerateFiles(
                    path: sourceFolderName,
                    searchPattern: search,
                    searchOption: SearchOption.AllDirectories
                )
                .Select(issueSourceFile =>
                    Path.GetRelativePath(relativeTo: templateFolderFullPath, path: Path.GetFullPath(issueSourceFile))
                )
                .Select(fileName => fileContext.MakeFile(fileName: fileName, prefix: prefix, apply: apply));
        }

        return [];
    }

    private async ValueTask UpdateDotNetAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        IReadOnlyList<PackageUpdate> packages,
        DotNetFiles dotNetFiles,
        int totalUpdates,
        CancellationToken cancellationToken
    )
    {
        BuildSettings buildSettings = await this._dotNetBuild.LoadBuildSettingsAsync(
            projects: dotNetFiles.Projects,
            cancellationToken: cancellationToken
        );

        // Always update global.json if needed before checking updating the last known good build
        string repoGlobalJson = Path.Combine(path1: dotNetFiles.SourceDirectory, path2: "global.json");

        if (File.Exists(repoGlobalJson))
        {
            bool changed = await this.UpdateGlobalJsonAsync(
                repoContext: repoContext,
                updateContext: updateContext,
                dotNetFiles: dotNetFiles,
                buildSettings: buildSettings,
                cancellationToken: cancellationToken
            );

            if (changed)
            {
                ++totalUpdates;
            }
        }

        totalUpdates += await this.UpdateResharperSettingsAsync(
            repoContext: repoContext,
            updateContext: updateContext,
            dotNetFiles: dotNetFiles,
            cancellationToken: cancellationToken
        );

        FileContext fileContext = new(UpdateContext: updateContext, RepoContext: repoContext);
        IEnumerable<CopyInstruction> filesToUpdate = GetDotNetFilesToUpdate(fileContext);

        totalUpdates += await this.MakeCopyInstructionChangesAsync(
            repoContext: repoContext,
            filesToUpdate: filesToUpdate,
            cancellationToken: cancellationToken
        );

        if (totalUpdates == 0)
        {
            // no updates in this run - so might be able to create a release
            await this._releaseGeneration.TryCreateNextPatchAsync(
                repoContext: repoContext,
                dotNetFiles: dotNetFiles,
                buildSettings: buildSettings,
                dotNetSettings: updateContext.DotNetSettings,
                packages: packages,
                releaseConfig: updateContext.ReleaseConfig,
                cancellationToken: cancellationToken
            );
        }
    }

    private async ValueTask<bool> UpdateLabelAsync(
        TemplateUpdateContext updateContext,
        RepoContext repoContext,
        IReadOnlyList<string> projects,
        CancellationToken cancellationToken
    )
    {
        if (!updateContext.TemplateConfig.GitHub.Labels.Generate)
        {
            return false;
        }

        string labelsFileName = Path.Combine(
            path1: repoContext.WorkingDirectory,
            path2: DOT_GITHUB_DIR,
            path3: "labels.yml"
        );
        string labelersFileName = Path.Combine(
            path1: repoContext.WorkingDirectory,
            path2: DOT_GITHUB_DIR,
            path3: "labeler.yml"
        );

        (string labels, string labeler) = this._labelsBuilder.BuildLabelsConfig(projects: projects);

        bool changed = await HaveLabelFilesChangedAsync(
            labelsFileName: labelsFileName,
            labelersFileName: labelersFileName,
            labels: labels,
            labeler: labeler,
            cancellationToken: cancellationToken
        );

        if (!changed)
        {
            return false;
        }

        await WriteLabelFilesAndCommitAsync(
            repoContext: repoContext,
            labelsFileName: labelsFileName,
            labelersFileName: labelersFileName,
            labels: labels,
            labeler: labeler,
            cancellationToken: cancellationToken
        );

        return true;
    }

    private static async ValueTask<bool> HaveLabelFilesChangedAsync(
        string labelsFileName,
        string labelersFileName,
        string labels,
        string labeler,
        CancellationToken cancellationToken
    )
    {
        if (
            await HasFileContentChangedAsync(
                fileName: labelsFileName,
                expectedContent: labels,
                cancellationToken: cancellationToken
            )
        )
        {
            return true;
        }

        return await HasFileContentChangedAsync(
            fileName: labelersFileName,
            expectedContent: labeler,
            cancellationToken: cancellationToken
        );
    }

    private static async ValueTask<bool> HasFileContentChangedAsync(
        string fileName,
        string expectedContent,
        CancellationToken cancellationToken
    )
    {
        if (!File.Exists(fileName))
        {
            return true;
        }

        string content = await File.ReadAllTextAsync(path: fileName, cancellationToken: cancellationToken);

        return !StringComparer.Ordinal.Equals(x: content, y: expectedContent);
    }

    private static async ValueTask WriteLabelFilesAndCommitAsync(
        RepoContext repoContext,
        string labelsFileName,
        string labelersFileName,
        string labels,
        string labeler,
        CancellationToken cancellationToken
    )
    {
        await File.WriteAllTextAsync(path: labelsFileName, contents: labels, cancellationToken: cancellationToken);
        await File.WriteAllTextAsync(path: labelersFileName, contents: labeler, cancellationToken: cancellationToken);
        await repoContext.Repository.CommitAsync(message: "[PR] Updated labels", cancellationToken: cancellationToken);
        await repoContext.Repository.PushAsync(cancellationToken);
    }

    private static IEnumerable<CopyInstruction> GetDotNetFilesToUpdate(FileContext fileContext)
    {
        foreach ((string fileName, string context) in fileContext.UpdateContext.TemplateConfig.DotNet.Files)
        {
            yield return fileContext.MakeFile(
                string.Join(separator: Path.DirectorySeparatorChar, "src", fileName),
                prefix: context
            );
        }
    }

    private async ValueTask<int> UpdatePartialFilesAsync(FileContext fileContext, CancellationToken cancellationToken)
    {
        int changes = 0;

        foreach (
            (string fileName, PartialFileConfig config) in fileContext.UpdateContext.TemplateConfig.General.PartialFiles
        )
        {
            bool changed = await this.UpdatePartialFileAsync(
                fileContext: fileContext,
                fileName: fileName,
                config: config,
                cancellationToken: cancellationToken
            );

            if (changed)
            {
                ++changes;
                await fileContext.RepoContext.Repository.PushAsync(cancellationToken);
            }
        }

        return changes;
    }

    private async ValueTask<bool> UpdatePartialFileAsync(
        FileContext fileContext,
        string fileName,
        PartialFileConfig config,
        CancellationToken cancellationToken
    )
    {
        string sourceFileName = Path.GetFullPath(Path.Combine(fileContext.UpdateContext.TemplateFolder, fileName));
        string targetFileName = Path.GetFullPath(Path.Combine(fileContext.RepoContext.WorkingDirectory, fileName));

        if (!File.Exists(sourceFileName))
        {
            this._logger.LogMissingPartialFileInTemplate(fileName: fileName, sourceFileName: sourceFileName);

            return false;
        }

        string sourceContent = await File.ReadAllTextAsync(path: sourceFileName, cancellationToken: cancellationToken);

        string? existingTargetContent = File.Exists(targetFileName)
            ? await File.ReadAllTextAsync(path: targetFileName, cancellationToken: cancellationToken)
            : null;

        string globallyMaintainedMarker = config.Match?.Begin ?? PartialFileHelper.DefaultGloballyMaintainedMarker;
        string locallyMaintainedMarker = config.Match?.End ?? PartialFileHelper.DefaultLocallyMaintainedMarker;

        string newContent = PartialFileHelper.BuildContent(
            globalContent: sourceContent,
            existingTargetContent: existingTargetContent,
            globallyMaintainedMarker: globallyMaintainedMarker,
            locallyMaintainedMarker: locallyMaintainedMarker
        );

        if (existingTargetContent is not null && StringComparer.Ordinal.Equals(x: existingTargetContent, y: newContent))
        {
            return false;
        }

        string? parent = Path.GetDirectoryName(targetFileName);

        if (!string.IsNullOrEmpty(parent))
        {
            Directory.CreateDirectory(parent);
        }

        await File.WriteAllTextAsync(path: targetFileName, contents: newContent, cancellationToken: cancellationToken);
        await fileContext.RepoContext.Repository.CommitAsync(
            message: $"[{config.Type}] Updated {fileName}",
            cancellationToken: cancellationToken
        );

        return true;
    }

    private static void ValidateConfigPaths(TemplateConfig config, string templateFolder)
    {
        foreach (string fileName in config.General.Files.Keys)
        {
            ResolveContainedPath(baseDirectory: templateFolder, relativePath: fileName);
        }

        foreach (string folderPath in config.General.MirrorFolders.Keys)
        {
            ResolveContainedPath(baseDirectory: templateFolder, relativePath: folderPath);
        }

        foreach (string fileName in config.General.PartialFiles.Keys)
        {
            ResolveContainedPath(baseDirectory: templateFolder, relativePath: fileName);
        }

        foreach (string fileName in config.GitHub.Files.Keys)
        {
            ResolveContainedPath(baseDirectory: templateFolder, relativePath: Path.Combine(DOT_GITHUB_DIR, fileName));
        }

        foreach (string fileName in config.DotNet.Files.Keys)
        {
            ResolveContainedPath(baseDirectory: templateFolder, relativePath: Path.Combine("src", fileName));
        }
    }

    private static void ResolveContainedPath(string baseDirectory, string relativePath)
    {
        if (Path.IsPathRooted(relativePath))
        {
            throw new ArgumentException(
                message: $"Path must be relative: '{relativePath}'",
                paramName: nameof(relativePath)
            );
        }

        string baseFullPath = Path.GetFullPath(path: baseDirectory);
        string resolvedFullPath = Path.GetFullPath(path: Path.Combine(path1: baseFullPath, path2: relativePath));
        StringComparison comparisonType =
            OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;
        string baseWithSeparator =
            baseFullPath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;

        if (!resolvedFullPath.StartsWith(value: baseWithSeparator, comparisonType: comparisonType))
        {
            throw new ArgumentException(
                message: $"Path escapes the base directory: '{relativePath}'",
                paramName: nameof(relativePath)
            );
        }
    }

    private void ValidateCleanupConflicts(TemplateConfig config, string templateFolder)
    {
        foreach ((string fileName, _) in config.Cleanup.Files)
        {
            string templateFilePath = Path.GetFullPath(Path.Combine(path1: templateFolder, path2: fileName));

            if (File.Exists(templateFilePath))
            {
                this._logger.LogCleanupConflict(fileName: fileName);
                throw new InvalidTemplateConfigException(
                    $"Template configuration conflict: '{fileName}' is listed in cleanup.files but still exists in the template. Remove it from the template or from cleanup.files to prevent repeated add/remove cycles."
                );
            }
        }
    }

    private async ValueTask<int> UpdateResharperSettingsAsync(
        RepoContext repoContext,
        TemplateUpdateContext updateContext,
        DotNetFiles dotNetFiles,
        CancellationToken cancellationToken
    )
    {
        if (!updateContext.TemplateConfig.DotNet.JetBrainsDotSettings)
        {
            return 0;
        }

        const string dotSettingsExtension = ".DotSettings";

        string templateSourceDirectory = Path.Combine(path1: updateContext.TemplateFolder, path2: "src");
        string? dotSettingsSourceFile = Directory
            .GetFiles(path: templateSourceDirectory, "*.sln" + dotSettingsExtension)
            .Concat(Directory.GetFiles(path: templateSourceDirectory, "*.slnx" + dotSettingsExtension))
            .FirstOrDefault();

        if (string.IsNullOrEmpty(dotSettingsSourceFile))
        {
            return 0;
        }

        int changes = 0;

        foreach (string targetSolutionFileName in dotNetFiles.Solutions)
        {
            string repoRelativeSolutionFileName = targetSolutionFileName[(repoContext.WorkingDirectory.Length + 1)..];
            string targetFileName = targetSolutionFileName + dotSettingsExtension;

            string commitMessage = $"Updated Resharper settings for {repoRelativeSolutionFileName}";
            CopyInstruction copyInstruction = new(
                SourceFileName: dotSettingsSourceFile,
                TargetFileName: targetFileName,
                Apply: NoChange,
                IsTargetNewer: NoVersionCheck,
                Message: commitMessage
            );

            bool changed = await this._fileUpdater.UpdateFileAsync(
                repoContext: repoContext,
                copyInstruction: copyInstruction,
                changelogUpdate: NoChangeLogUpdateAsync,
                cancellationToken: cancellationToken
            );

            if (changed)
            {
                ++changes;
                await repoContext.Repository.PushAsync(cancellationToken);
            }
        }

        return changes;
    }

    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0051: Method is too long",
        Justification = "To be refactored"
    )]
    private async ValueTask<bool> UpdateGlobalJsonAsync(
        RepoContext repoContext,
        TemplateUpdateContext updateContext,
        DotNetFiles dotNetFiles,
        BuildSettings buildSettings,
        CancellationToken cancellationToken
    )
    {
        if (!updateContext.TemplateConfig.DotNet.GlobalJson)
        {
            return false;
        }

        string templateGlobalJsonFileName = Path.Combine(
            path1: updateContext.TemplateFolder,
            path2: "src",
            path3: "global.json"
        );
        string targetGlobalJsonFileName = Path.Combine(path1: dotNetFiles.SourceDirectory, path2: "global.json");

        const string messagePrefix = "SDK - Updated DotNet SDK to ";
        string message = messagePrefix + updateContext.DotNetSettings.SdkVersion;

        const string branchPrefix = "depends/dotnet/sdk/";
        string branchName = branchPrefix + updateContext.DotNetSettings.SdkVersion;
        string invalidBranchName = branchPrefix + Guid.NewGuid();

        DotNetVersionSettings solutionDotNetSettings = await this._globalJson.LoadGlobalJsonAsync(
            baseFolder: repoContext.WorkingDirectory,
            cancellationToken: cancellationToken
        );

        bool branchCreated = false;

        try
        {
            CopyInstruction copyInstruction = new(
                SourceFileName: templateGlobalJsonFileName,
                TargetFileName: targetGlobalJsonFileName,
                Apply: NoChange,
                IsTargetNewer: GlobalSdkVersionCheck,
                Message: message
            );
            bool changed = await this._fileUpdater.UpdateFileAsync(
                repoContext: repoContext,
                copyInstruction: copyInstruction,
                changelogUpdate: ChangelogUpdateAsync,
                cancellationToken: cancellationToken
            );

            if (changed)
            {
                if (branchCreated)
                {
                    await repoContext.Repository.PushOriginAsync(
                        branchName: branchName,
                        upstream: GitConstants.Upstream,
                        cancellationToken: cancellationToken
                    );
                    await repoContext.Repository.RemoveBranchesForPrefixAsync(
                        branchForUpdate: branchName,
                        branchPrefix: branchPrefix,
                        upstream: GitConstants.Upstream,
                        cancellationToken: cancellationToken
                    );
                    await repoContext.Repository.ResetToDefaultBranchAsync(
                        upstream: GitConstants.Upstream,
                        cancellationToken: cancellationToken
                    );
                }
                else
                {
                    await repoContext.Repository.PushAsync(cancellationToken);
                    await repoContext.Repository.RemoveBranchesForPrefixAsync(
                        branchForUpdate: invalidBranchName,
                        branchPrefix: branchPrefix,
                        upstream: GitConstants.Upstream,
                        cancellationToken: cancellationToken
                    );
                }

                await this.UpdateTrackingHashAsync(
                    repoContext: repoContext,
                    updateContext: updateContext,
                    cancellationToken: cancellationToken
                );
            }
            else
            {
                await repoContext.Repository.RemoveBranchesForPrefixAsync(
                    branchForUpdate: invalidBranchName,
                    branchPrefix: branchPrefix,
                    upstream: GitConstants.Upstream,
                    cancellationToken: cancellationToken
                );
            }

            return changed;
        }
        catch (BranchAlreadyExistsException)
        {
            return false;
        }
        finally
        {
            await repoContext.Repository.ResetToDefaultBranchAsync(
                upstream: GitConstants.Upstream,
                cancellationToken: cancellationToken
            );
        }

        async ValueTask ChangelogUpdateAsync(CancellationToken token)
        {
            if (!repoContext.IsTemplateRepo())
            {
                await this._changeLogUpdater.RemoveEntryAsync(
                    changeLogFileName: repoContext.ChangeLogFileName,
                    language: this._changeLogLanguage,
                    type: CHANGELOG_ENTRY_TYPE,
                    message: messagePrefix,
                    cancellationToken: token
                );
                await this._changeLogUpdater.AddEntryAsync(
                    changeLogFileName: repoContext.ChangeLogFileName,
                    language: this._changeLogLanguage,
                    type: CHANGELOG_ENTRY_TYPE,
                    message: message,
                    cancellationToken: token
                );
            }

            bool ok =
                !dotNetFiles.HasSolutions
                || dotNetFiles.Projects is []
                || await this.CheckBuildAsync(
                    updateContext: updateContext,
                    dotNetFiles: dotNetFiles,
                    buildSettings: buildSettings,
                    cancellationToken: token
                );

            if (!ok)
            {
                if (repoContext.Repository.DoesBranchExist(branchName))
                {
                    throw new BranchAlreadyExistsException(branchName);
                }

                await repoContext.Repository.CreateBranchAsync(branchName: branchName, cancellationToken: token);

                branchCreated = true;
            }
        }

        bool GlobalSdkVersionCheck(byte[] source, byte[] target)
        {
            if (solutionDotNetSettings.SdkVersion is null)
            {
                // older/invalid
                this._logger.LogInformation("No Target SDK Version");

                return false;
            }

            if (updateContext.DotNetSettings.SdkVersion is null)
            {
                // Newer
                this._logger.LogInformation("No Source SDK Version");

                return true;
            }

            NuGetVersion targetVersion = new(solutionDotNetSettings.SdkVersion);
            NuGetVersion sourceVersion = new(updateContext.DotNetSettings.SdkVersion);

            this._logger.ComparingSdkVersions(sourceVersion, targetVersion);

            return VersionCheck.IsDotNetSdkTargetNewer(sourceVersion: sourceVersion, targetVersion: targetVersion);
        }
    }

    private static (byte[] source, bool changed) NoChange(byte[] source)
    {
        return (source, false);
    }

    private static bool NoVersionCheck(byte[] source, byte[] target)
    {
        return false;
    }

    private async ValueTask<bool> CheckBuildAsync(
        TemplateUpdateContext updateContext,
        DotNetFiles dotNetFiles,
        BuildSettings buildSettings,
        CancellationToken cancellationToken
    )
    {
        try
        {
            BuildContext buildContext = new(
                SourceDirectory: dotNetFiles.SourceDirectory,
                BuildSettings: buildSettings,
                new(PreRelease: true)
            );
            await this._dotNetSolutionCheck.PreCheckAsync(
                solutions: dotNetFiles.Solutions,
                repositoryDotNetSettings: updateContext.DotNetSettings,
                templateDotNetSettings: updateContext.DotNetSettings,
                cancellationToken: cancellationToken
            );

            await this._dotNetBuild.BuildAsync(buildContext: buildContext, cancellationToken: cancellationToken);

            return true;
        }
        catch (SolutionCheckFailedException)
        {
            return false;
        }
        catch (DotNetBuildErrorException)
        {
            return false;
        }
    }

    private async ValueTask<TemplateUpdateContext> BuildUpdateContextAsync(
        IGitRepository templateRepo,
        string workFolder,
        string trackingFileName,
        string templateConfigFileName,
        string releaseConfigFileName,
        CancellationToken cancellationToken
    )
    {
        TemplateConfig templateConfig = await this._templateConfigLoader.LoadConfigAsync(
            path: templateConfigFileName,
            cancellationToken: cancellationToken
        );

        string templateFolder = templateRepo.WorkingDirectory;

        ValidateConfigPaths(config: templateConfig, templateFolder: templateFolder);
        this.ValidateCleanupConflicts(config: templateConfig, templateFolder: templateFolder);

        DotNetVersionSettings dotNetSettings = await this._globalJson.LoadGlobalJsonAsync(
            baseFolder: templateFolder,
            cancellationToken: cancellationToken
        );

        IReadOnlyList<Version> installedDotNetSdks = await this._dotNetVersion.GetInstalledSdksAsync(cancellationToken);

        if (
            dotNetSettings.SdkVersion is not null
            && Version.TryParse(input: dotNetSettings.SdkVersion, out Version? sdkVersion)
        )
        {
            if (!installedDotNetSdks.Contains(sdkVersion))
            {
                this._logger.LogMissingSdk(sdkVersion: sdkVersion, installedSdks: installedDotNetSdks);

                throw new DotNetBuildErrorException("SDK version specified in global.json is not installed");
            }
        }

        ReleaseConfig releaseConfig = await this._releaseConfigLoader.LoadAsync(
            path: releaseConfigFileName,
            cancellationToken: cancellationToken
        );

        return new(
            WorkFolder: workFolder,
            TemplateFolder: templateFolder,
            TrackingFileName: trackingFileName,
            TemplateConfig: templateConfig,
            DotNetSettings: dotNetSettings,
            ReleaseConfig: releaseConfig
        );
    }

    private ValueTask LoadTrackingCacheAsync(string? trackingFile, in CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(trackingFile))
        {
            return ValueTask.CompletedTask;
        }

        if (!File.Exists(trackingFile))
        {
            return ValueTask.CompletedTask;
        }

        return this._trackingCache.LoadAsync(fileName: trackingFile, cancellationToken: cancellationToken);
    }

    // Runs from finally blocks, including when the run is being cancelled: that is exactly when the cache
    // most needs persisting, so the save ignores the caller's token, and its failure is logged rather than
    // thrown so it cannot replace the exception already propagating.
    private async ValueTask TrySaveTrackingCacheAsync(string? trackingFile)
    {
        if (string.IsNullOrWhiteSpace(trackingFile))
        {
            return;
        }

        try
        {
            await this._trackingCache.SaveAsync(fileName: trackingFile, cancellationToken: CancellationToken.None);
        }
        catch (Exception exception)
        {
            this._logger.LogFailedToSaveTrackingCache(fileName: trackingFile, exception: exception);
        }
    }

    [DebuggerDisplay("Template: {UpdateContext.TemplateFolder}, Repo: {RepoContext.WorkingDirectory}")]
    [StructLayout(LayoutKind.Auto)]
    private readonly record struct FileContext(TemplateUpdateContext UpdateContext, RepoContext RepoContext)
    {
        public CopyInstruction MakeFile(string fileName, string prefix)
        {
            return this.MakeFile(fileName: fileName, prefix: prefix, apply: NoChange);
        }

        public CopyInstruction MakeFile(
            string fileName,
            string prefix,
            Func<byte[], (byte[] bytes, bool changed)> apply
        )
        {
            string sourceFileName = Path.GetFullPath(Path.Combine(this.UpdateContext.TemplateFolder, fileName));
            string targetFileName = Path.GetFullPath(Path.Combine(this.RepoContext.WorkingDirectory, fileName));

            return new(
                SourceFileName: sourceFileName,
                TargetFileName: targetFileName,
                Apply: apply,
                IsTargetNewer: (_, _) => false,
                $"[{prefix}] Updated {fileName}"
            );
        }
    }
}
