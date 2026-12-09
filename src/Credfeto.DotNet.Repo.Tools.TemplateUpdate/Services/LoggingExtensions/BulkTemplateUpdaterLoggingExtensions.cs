using System;
using System.Collections.Generic;
using Credfeto.DotNet.Repo.Tools.Models;
using Microsoft.Extensions.Logging;
using NuGet.Versioning;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services.LoggingExtensions;

internal static partial class BulkTemplateUpdaterLoggingExtensions
{
    [LoggerMessage(EventId = 1, Level = LogLevel.Error, Message = "Solution check failed")]
    public static partial void LogSolutionCheckFailed(this ILogger<BulkTemplateUpdater> logger, Exception exception);

    [LoggerMessage(EventId = 2, Level = LogLevel.Error, Message = "Build failed (On repo check)")]
    public static partial void LogBuildFailedOnRepoCheck(this ILogger<BulkTemplateUpdater> logger, Exception exception);

    [LoggerMessage(EventId = 3, Level = LogLevel.Warning, Message = "Release created - aborting run")]
    public static partial void LogReleaseCreatedAbortingRun(
        this ILogger<BulkTemplateUpdater> logger,
        Exception exception
    );

    [LoggerMessage(EventId = 4, Level = LogLevel.Information, Message = "[CACHE] Pre-loading cached packages")]
    public static partial void LogPreLoadingCachedPackages(this ILogger<BulkTemplateUpdater> logger);

    [LoggerMessage(EventId = 5, Level = LogLevel.Information, Message = "[CACHE] Updating {packageId}")]
    public static partial void LogUpdatingCachedPackage(this ILogger<BulkTemplateUpdater> logger, string packageId);

    [LoggerMessage(
        EventId = 6,
        Level = LogLevel.Information,
        Message = "[CACHE] Update {packageId} updated {count} packages"
    )]
    public static partial void LogUpdatedCachedPackages(
        this ILogger<BulkTemplateUpdater> logger,
        string packageId,
        int count
    );

    [LoggerMessage(EventId = 7, Level = LogLevel.Information, Message = "[CACHE] Total package updates: {count}")]
    public static partial void LogUpdatedCachedPackagesTotal(this ILogger<BulkTemplateUpdater> logger, int count);

    [LoggerMessage(EventId = 8, Level = LogLevel.Information, Message = "Processing {repo}")]
    public static partial void LogProcessingRepo(this ILogger<BulkTemplateUpdater> logger, string repo);

    [LoggerMessage(EventId = 9, Level = LogLevel.Warning, Message = "No CHANGELOG.md found")]
    public static partial void LogNoChangelogFound(this ILogger<BulkTemplateUpdater> logger);

    [LoggerMessage(EventId = 10, Level = LogLevel.Warning, Message = "No DotNet files found")]
    public static partial void LogNoDotNetFilesFound(this ILogger<BulkTemplateUpdater> logger);

    [LoggerMessage(EventId = 11, Level = LogLevel.Information, Message = "Resetting {clonePath} to {branch}")]
    private static partial void LogResettingToDefault(
        this ILogger<BulkTemplateUpdater> logger,
        string clonePath,
        string branch
    );

    public static void LogResettingToDefault(this ILogger<BulkTemplateUpdater> logger, in RepoContext repoContext)
    {
        logger.LogResettingToDefault(clonePath: repoContext.ClonePath, branch: repoContext.DefaultBranch);
    }

    [LoggerMessage(
        EventId = 12,
        Level = LogLevel.Information,
        Message = "{clonePath}: Committing {packageId} ({version}) to {branch}"
    )]
    private static partial void LogCommittingPackageToBranch(
        this ILogger<BulkTemplateUpdater> logger,
        string clonePath,
        string packageId,
        string version,
        string branch
    );

    public static void LogCommittingToDefault(
        this ILogger<BulkTemplateUpdater> logger,
        in RepoContext repoContext,
        string packageId,
        string version
    )
    {
        logger.LogCommittingPackageToBranch(
            clonePath: repoContext.ClonePath,
            packageId: packageId,
            version: version,
            branch: repoContext.DefaultBranch
        );
    }

    public static void LogCommittingToNamedBranch(
        this ILogger<BulkTemplateUpdater> logger,
        in RepoContext repoContext,
        string branch,
        string packageId,
        string version
    )
    {
        logger.LogCommittingPackageToBranch(
            clonePath: repoContext.ClonePath,
            packageId: packageId,
            version: version,
            branch: branch
        );
    }

    [LoggerMessage(
        EventId = 13,
        Level = LogLevel.Information,
        Message = "{clonePath}: Skipping commit of {packageId} {version} as branch {branch} already exists"
    )]
    private static partial void LogSkippingPackageCommit(
        this ILogger<BulkTemplateUpdater> logger,
        string clonePath,
        string packageId,
        string version,
        string branch
    );

    public static void LogSkippingPackageCommit(
        this ILogger<BulkTemplateUpdater> logger,
        in RepoContext repoContext,
        string branch,
        string packageId,
        string version
    )
    {
        logger.LogSkippingPackageCommit(
            clonePath: repoContext.ClonePath,
            packageId: packageId,
            version: version,
            branch: branch
        );
    }

    [LoggerMessage(EventId = 14, Level = LogLevel.Error, Message = "Build failed (after updating package)")]
    public static partial void LogBuildFailedAfterPackageUpdate(
        this ILogger<BulkTemplateUpdater> logger,
        Exception exception
    );

    [LoggerMessage(EventId = 15, Level = LogLevel.Warning, Message = "{message}")]
    public static partial void LogReleaseCreated(
        this ILogger<BulkTemplateUpdater> logger,
        string message,
        Exception exception
    );

    [LoggerMessage(
        EventId = 16,
        Level = LogLevel.Warning,
        Message = "SDK {sdkVersion} was requested, but not installed.  Currently installed SDKS: {installedSdks}"
    )]
    private static partial void LogMissingSdk(
        this ILogger<BulkTemplateUpdater> logger,
        string sdkVersion,
        string installedSdks
    );

    public static void LogMissingSdk(
        this ILogger<BulkTemplateUpdater> logger,
        Version sdkVersion,
        IReadOnlyList<Version> installedSdks
    )
    {
        logger.LogMissingSdk(sdkVersion.ToString(), string.Join(separator: ", ", values: installedSdks));
    }

    [LoggerMessage(EventId = 17, Level = LogLevel.Error, Message = "Could not create release: {message}")]
    public static partial void LogBuildFailedOnCreateRelease(
        this ILogger<BulkTemplateUpdater> logger,
        string message,
        Exception exception
    );

    [LoggerMessage(EventId = 18, Level = LogLevel.Error, Message = "Skipping repo as {repo} is locked: {message}")]
    public static partial void LogRepoLocked(
        this ILogger<BulkTemplateUpdater> logger,
        string repo,
        string message,
        Exception exception
    );

    [LoggerMessage(
        EventId = 19,
        Level = LogLevel.Information,
        Message = "Comparing SDK Versions: {sourceVersion} -> {targetVersion}"
    )]
    public static partial void ComparingSdkVersions(
        this ILogger<BulkTemplateUpdater> logger,
        NuGetVersion sourceVersion,
        NuGetVersion targetVersion
    );

    [LoggerMessage(
        EventId = 20,
        Level = LogLevel.Error,
        Message = "Configured partial file '{fileName}' is missing from the template. Expected source file: '{sourceFileName}'."
    )]
    public static partial void LogMissingPartialFileInTemplate(
        this ILogger<BulkTemplateUpdater> logger,
        string fileName,
        string sourceFileName
    );

    [LoggerMessage(
        EventId = 21,
        Level = LogLevel.Error,
        Message = "Template config conflict: '{fileName}' is listed in cleanup.files but still exists in the template. Remove it from the template or from cleanup.files to prevent repeated add/remove cycles."
    )]
    public static partial void LogCleanupConflict(this ILogger<BulkTemplateUpdater> logger, string fileName);

    [LoggerMessage(
        EventId = 22,
        Level = LogLevel.Error,
        Message = "Skipping repo as {repo} failed to update: {message}"
    )]
    public static partial void LogRepoUpdateFailed(
        this ILogger<BulkTemplateUpdater> logger,
        string repo,
        string message,
        Exception exception
    );

    [LoggerMessage(
        EventId = 23,
        Level = LogLevel.Information,
        Message = "{clonePath}: Removed cleanup file {fileName}"
    )]
    public static partial void LogRemovedCleanupFile(
        this ILogger<BulkTemplateUpdater> logger,
        string clonePath,
        string fileName
    );

    [LoggerMessage(EventId = 24, Level = LogLevel.Error, Message = "Failed to save tracking cache to {fileName}")]
    public static partial void LogFailedToSaveTrackingCache(
        this ILogger<BulkTemplateUpdater> logger,
        string fileName,
        Exception exception
    );

    [LoggerMessage(
        EventId = 25,
        Level = LogLevel.Information,
        Message = "{clonePath}: Removed {fileName} as it is not in the template mirror folder {folderPath}"
    )]
    public static partial void LogRemovedMirrorFolderOrphan(
        this ILogger<BulkTemplateUpdater> logger,
        string clonePath,
        string folderPath,
        string fileName
    );
}
