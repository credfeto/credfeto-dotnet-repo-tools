using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.ChangeLog;
using Credfeto.ChangeLog.Services;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.DotNet.Interfaces;
using Credfeto.DotNet.Repo.Tools.Git.Interfaces;
using Credfeto.DotNet.Repo.Tools.Models;
using Credfeto.DotNet.Repo.Tools.Models.Packages;
using Credfeto.DotNet.Repo.Tools.Packages.Interfaces;
using Credfeto.DotNet.Repo.Tools.Release.Interfaces;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Exceptions;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Interfaces;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Models;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;
using Credfeto.DotNet.Repo.Tracking.Interfaces;
using FunFair.Test.Common;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NSubstitute;
using NSubstitute.ExceptionExtensions;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

public sealed class BulkTemplateUpdaterTests : TestBase, IDisposable
{
    private const string REPO_URL = "git@github.com:test/test-repo.git";
    private const string TEMPLATE_REPO_URL = "git@github.com:test/foo-template.git";
    private const string TRACKING_HASH = "template-tracking-hash";
    private const string CLEANUP_FILE_NAME = "obsolete-file.yml";
    private const string CLEANUP_COMMIT_MESSAGE = "Removed: chore";

    private readonly string _tempFolder;
    private readonly IBulkTemplateUpdater _bulkTemplateUpdater;

    private readonly ITrackingCache _trackingCache;
    private readonly ITrackingHashGenerator _trackingHashGenerator;
    private readonly ITemplateConfigLoader _templateConfigLoader;
    private readonly IGlobalJson _globalJson;
    private readonly IDotNetVersion _dotNetVersion;
    private readonly IDotNetFilesDetector _dotNetFilesDetector;
    private readonly IDependaBotConfigBuilder _dependaBotConfigBuilder;
    private readonly IGitRepositoryFactory _gitRepositoryFactory;
    private readonly IFileUpdater _fileUpdater;
    private readonly IChangeLogUpdater _changeLogUpdater;
    private readonly IDotNetBuild _dotNetBuild;
    private readonly IDotNetSolutionCheck _dotNetSolutionCheck;

    public BulkTemplateUpdaterTests()
    {
        this._tempFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(this._tempFolder);

        this._trackingCache = GetSubstitute<ITrackingCache>();
        this._trackingHashGenerator = GetSubstitute<ITrackingHashGenerator>();
        this._templateConfigLoader = GetSubstitute<ITemplateConfigLoader>();
        this._globalJson = GetSubstitute<IGlobalJson>();
        this._dotNetVersion = GetSubstitute<IDotNetVersion>();
        this._dotNetFilesDetector = GetSubstitute<IDotNetFilesDetector>();
        this._dependaBotConfigBuilder = GetSubstitute<IDependaBotConfigBuilder>();
        this._fileUpdater = GetSubstitute<IFileUpdater>();
        this._dotNetBuild = GetSubstitute<IDotNetBuild>();
        this._dotNetSolutionCheck = GetSubstitute<IDotNetSolutionCheck>();

        IBulkPackageConfigLoader bulkPackageConfigLoader = GetSubstitute<IBulkPackageConfigLoader>();
        this._gitRepositoryFactory = GetSubstitute<IGitRepositoryFactory>();
        IReleaseConfigLoader releaseConfigLoader = GetSubstitute<IReleaseConfigLoader>();

        this._changeLogUpdater = GetSubstitute<IChangeLogUpdater>();

        ServiceProvider changeLogServices = new ServiceCollection().AddChangeLog().BuildServiceProvider();
        IChangeLogLanguageFactory changeLogLanguageFactory =
            changeLogServices.GetRequiredService<IChangeLogLanguageFactory>();

        this._bulkTemplateUpdater = new BulkTemplateUpdater(
            trackingCache: this._trackingCache,
            trackingHashGenerator: this._trackingHashGenerator,
            globalJson: this._globalJson,
            dotNetFilesDetector: this._dotNetFilesDetector,
            dotNetVersion: this._dotNetVersion,
            dotNetSolutionCheck: this._dotNetSolutionCheck,
            dotNetBuild: this._dotNetBuild,
            releaseConfigLoader: releaseConfigLoader,
            releaseGeneration: GetSubstitute<IReleaseGeneration>(),
            gitRepositoryFactory: this._gitRepositoryFactory,
            bulkPackageConfigLoader: bulkPackageConfigLoader,
            fileUpdater: this._fileUpdater,
            dependaBotConfigBuilder: this._dependaBotConfigBuilder,
            labelsBuilder: GetSubstitute<ILabelsBuilder>(),
            templateConfigLoader: this._templateConfigLoader,
            changeLogDetector: new ChangeLogDetector(),
            changeLogUpdater: this._changeLogUpdater,
            changeLogLanguageFactory: changeLogLanguageFactory,
            logger: GetSubstitute<ILogger<BulkTemplateUpdater>>()
        );

        this.SetupDefaultMocks(
            gitRepositoryFactory: this._gitRepositoryFactory,
            bulkPackageConfigLoader: bulkPackageConfigLoader,
            releaseConfigLoader: releaseConfigLoader
        );
    }

    public void Dispose()
    {
        if (Directory.Exists(this._tempFolder))
        {
            Directory.Delete(path: this._tempFolder, recursive: true);
        }
    }

    private void SetupDefaultMocks(
        IGitRepositoryFactory gitRepositoryFactory,
        IBulkPackageConfigLoader bulkPackageConfigLoader,
        IReleaseConfigLoader releaseConfigLoader
    )
    {
        IGitRepository templateRepo = GetSubstitute<IGitRepository>();
        templateRepo.WorkingDirectory.Returns(this._tempFolder);

        gitRepositoryFactory
            .OpenOrCloneAsync(
                workDir: Arg.Any<string>(),
                repoUrl: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(templateRepo);

        bulkPackageConfigLoader
            .LoadAsync(path: Arg.Any<string>(), cancellationToken: Arg.Any<CancellationToken>())
            .Returns([]);

        this._templateConfigLoader.LoadConfigAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(EmptyTemplateConfig());

        this._globalJson.LoadGlobalJsonAsync(
                baseFolder: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(new DotNetVersionSettings(SdkVersion: null, AllowPreRelease: false));

        IReadOnlyList<Version> noInstalledSdks = [];
        this._dotNetVersion.GetInstalledSdksAsync(cancellationToken: Arg.Any<CancellationToken>())
            .Returns(noInstalledSdks);

        releaseConfigLoader
            .LoadAsync(path: Arg.Any<string>(), cancellationToken: Arg.Any<CancellationToken>())
            .Returns(
                new ReleaseConfig(
                    AutoReleasePendingPackages: 0,
                    MinimumHoursBeforeAutoRelease: 0,
                    InactivityHoursBeforeAutoRelease: 0,
                    NeverRelease: [],
                    AllowedAutoUpgrade: [],
                    AlwaysMatch: []
                )
            );
    }

    [SuppressMessage(
        category: "Style",
        checkId: "IDE0028: Collection initialization can be simplified",
        Justification = "A collection expression cannot pass an IEqualityComparer to the Dictionary constructor; simplifying would silently drop Ordinal and change lookup semantics"
    )]
    private static TemplateConfig EmptyTemplateConfig()
    {
        return new TemplateConfig(
            general: new GeneralTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal)),
            gitHub: new GitHubTemplateConfig(
                issueTemplates: false,
                pullRequestTemplates: false,
                actions: false,
                linters: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                dependabot: new DependabotTemplateConfig(generate: false),
                labels: new LabelsTemplateConfig(generate: false)
            ),
            dotNet: new DotnetTemplateConfig(
                globalJson: false,
                jetBrainsDotSettings: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal)
            ),
            cleanup: new CleanupTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal))
        );
    }

    [Fact]
    public async Task BulkUpdateWithNoTrackingFileAndNoRepositoriesCompletesSuccessfully()
    {
        await this._bulkTemplateUpdater.BulkUpdateAsync(
            templateRepository: "git@github.com:template/repo.git",
            trackingFileName: string.Empty,
            packagesFileName: "/packages.json",
            workFolder: this._tempFolder,
            templateConfigFileName: "/template.json",
            releaseConfigFileName: "/release.json",
            repositories: [],
            cancellationToken: this.CancellationToken()
        );

        await this._trackingCache.DidNotReceive().LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await this._trackingCache.DidNotReceive().SaveAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkUpdateWithNonexistentTrackingFileSkipsLoadButDoesSave()
    {
        string nonexistentTrackingFile = Path.Combine(this._tempFolder, "nonexistent-tracking.json");

        await this._bulkTemplateUpdater.BulkUpdateAsync(
            templateRepository: "git@github.com:template/repo.git",
            trackingFileName: nonexistentTrackingFile,
            packagesFileName: "/packages.json",
            workFolder: this._tempFolder,
            templateConfigFileName: "/template.json",
            releaseConfigFileName: "/release.json",
            repositories: [],
            cancellationToken: this.CancellationToken()
        );

        await this._trackingCache.DidNotReceive().LoadAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await this
            ._trackingCache.Received(1)
            .SaveAsync(fileName: nonexistentTrackingFile, cancellationToken: Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkUpdateWithExistingTrackingFileLoadsAndSavesTracking()
    {
        string trackingFile = Path.Combine(this._tempFolder, "tracking.json");
        await File.WriteAllTextAsync(path: trackingFile, contents: "{}", cancellationToken: this.CancellationToken());

        await this._bulkTemplateUpdater.BulkUpdateAsync(
            templateRepository: "git@github.com:template/repo.git",
            trackingFileName: trackingFile,
            packagesFileName: "/packages.json",
            workFolder: this._tempFolder,
            templateConfigFileName: "/template.json",
            releaseConfigFileName: "/release.json",
            repositories: [],
            cancellationToken: this.CancellationToken()
        );

        await this
            ._trackingCache.Received(1)
            .LoadAsync(fileName: trackingFile, cancellationToken: Arg.Any<CancellationToken>());
        await this
            ._trackingCache.Received(1)
            .SaveAsync(fileName: trackingFile, cancellationToken: Arg.Any<CancellationToken>());
    }

    private async Task RunCancelledBulkUpdateAsync(string trackingFile)
    {
        this._gitRepositoryFactory.OpenOrCloneAsync(
                workDir: Arg.Any<string>(),
                repoUrl: REPO_URL,
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .ThrowsAsync(new OperationCanceledException("Cancelled"));

        using CancellationTokenSource cts = new();
        await cts.CancelAsync();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            this
                ._bulkTemplateUpdater.BulkUpdateAsync(
                    templateRepository: "git@github.com:template/repo.git",
                    trackingFileName: trackingFile,
                    packagesFileName: "/packages.json",
                    workFolder: this._tempFolder,
                    templateConfigFileName: "/template.json",
                    releaseConfigFileName: "/release.json",
                    repositories: [REPO_URL],
                    cancellationToken: cts.Token
                )
                .AsTask()
        );
    }

    [Fact]
    public async Task BulkUpdateWhenCancelledStillSavesTrackingCacheWithUncancelledTokenAsync()
    {
        string trackingFile = Path.Combine(this._tempFolder, "tracking-cancelled.json");

        await this.RunCancelledBulkUpdateAsync(trackingFile);

        await this
            ._trackingCache.Received(2)
            .SaveAsync(
                fileName: trackingFile,
                cancellationToken: Arg.Is<CancellationToken>(t => !t.IsCancellationRequested)
            );
    }

    [Fact]
    public async Task BulkUpdateWhenCancelledAndTrackingSaveFailsPropagatesOriginalCancellationAsync()
    {
        string trackingFile = Path.Combine(this._tempFolder, "tracking-cancelled-save-fails.json");
        this._trackingCache.SaveAsync(fileName: trackingFile, cancellationToken: Arg.Any<CancellationToken>())
            .ThrowsAsync(new IOException("Disk full"));

        await this.RunCancelledBulkUpdateAsync(trackingFile);

        await this
            ._trackingCache.Received(2)
            .SaveAsync(fileName: trackingFile, cancellationToken: Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkUpdateWithSdkVersionNullCompletesSuccessfully()
    {
        await this._bulkTemplateUpdater.BulkUpdateAsync(
            templateRepository: "git@github.com:template/repo.git",
            trackingFileName: string.Empty,
            packagesFileName: "/packages.json",
            workFolder: this._tempFolder,
            templateConfigFileName: "/template.json",
            releaseConfigFileName: "/release.json",
            repositories: [],
            cancellationToken: this.CancellationToken()
        );

        await this._dotNetVersion.Received(1).GetInstalledSdksAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkUpdateWithInstalledSdkVersionCompletesSuccessfully()
    {
        Version sdkVersion = new(9, 0, 300);

        this._globalJson.LoadGlobalJsonAsync(
                baseFolder: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(new DotNetVersionSettings(SdkVersion: sdkVersion.ToString(), AllowPreRelease: false));

        IReadOnlyList<Version> installedSdks = [sdkVersion];
        this._dotNetVersion.GetInstalledSdksAsync(cancellationToken: Arg.Any<CancellationToken>())
            .Returns(installedSdks);

        await this._bulkTemplateUpdater.BulkUpdateAsync(
            templateRepository: "git@github.com:template/repo.git",
            trackingFileName: string.Empty,
            packagesFileName: "/packages.json",
            workFolder: this._tempFolder,
            templateConfigFileName: "/template.json",
            releaseConfigFileName: "/release.json",
            repositories: [],
            cancellationToken: this.CancellationToken()
        );

        await this._dotNetVersion.Received(1).GetInstalledSdksAsync(cancellationToken: Arg.Any<CancellationToken>());
    }

    [Fact]
    public Task BulkUpdateWithSdkVersionNotInstalledThrows()
    {
        Version sdkVersion = new(9, 0, 300);

        this._globalJson.LoadGlobalJsonAsync(
                baseFolder: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(new DotNetVersionSettings(SdkVersion: sdkVersion.ToString(), AllowPreRelease: false));

        IReadOnlyList<Version> noSdks = [];
        this._dotNetVersion.GetInstalledSdksAsync(cancellationToken: Arg.Any<CancellationToken>()).Returns(noSdks);

        return Assert.ThrowsAsync<DotNetBuildErrorException>(() =>
            this
                ._bulkTemplateUpdater.BulkUpdateAsync(
                    templateRepository: "git@github.com:template/repo.git",
                    trackingFileName: string.Empty,
                    packagesFileName: "/packages.json",
                    workFolder: this._tempFolder,
                    templateConfigFileName: "/template.json",
                    releaseConfigFileName: "/release.json",
                    repositories: [],
                    cancellationToken: this.CancellationToken()
                )
                .AsTask()
        );
    }

    [Fact]
    [SuppressMessage(
        category: "Style",
        checkId: "IDE0028: Collection initialization can be simplified",
        Justification = "A collection expression cannot pass an IEqualityComparer to the Dictionary constructor; simplifying would silently drop Ordinal and change lookup semantics"
    )]
    public async Task BulkUpdateWithCleanupFileExistingInTemplateFolderThrows()
    {
        string conflictingFile = Path.Combine(this._tempFolder, "old-file.txt");
        await File.WriteAllTextAsync(
            path: conflictingFile,
            contents: "test",
            cancellationToken: this.CancellationToken()
        );

        TemplateConfig configWithCleanup = new(
            general: new GeneralTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal)),
            gitHub: new GitHubTemplateConfig(
                issueTemplates: false,
                pullRequestTemplates: false,
                actions: false,
                linters: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                dependabot: new DependabotTemplateConfig(generate: false),
                labels: new LabelsTemplateConfig(generate: false)
            ),
            dotNet: new DotnetTemplateConfig(
                globalJson: false,
                jetBrainsDotSettings: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal)
            ),
            cleanup: new CleanupTemplateConfig(
                files: new Dictionary<string, string>(StringComparer.Ordinal) { ["old-file.txt"] = "chore" }
            )
        );

        this._templateConfigLoader.LoadConfigAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(configWithCleanup);

        await Assert.ThrowsAsync<InvalidTemplateConfigException>(() =>
            this
                ._bulkTemplateUpdater.BulkUpdateAsync(
                    templateRepository: "git@github.com:template/repo.git",
                    trackingFileName: string.Empty,
                    packagesFileName: "/packages.json",
                    workFolder: this._tempFolder,
                    templateConfigFileName: "/template.json",
                    releaseConfigFileName: "/release.json",
                    repositories: [],
                    cancellationToken: this.CancellationToken()
                )
                .AsTask()
        );
    }

    [SuppressMessage(
        category: "Style",
        checkId: "IDE0028: Collection initialization can be simplified",
        Justification = "A collection expression cannot pass an IEqualityComparer to the Dictionary constructor; simplifying would silently drop Ordinal and change lookup semantics"
    )]
    private static TemplateConfig DependabotEnabledTemplateConfig()
    {
        return new TemplateConfig(
            general: new GeneralTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal)),
            gitHub: new GitHubTemplateConfig(
                issueTemplates: false,
                pullRequestTemplates: false,
                actions: false,
                linters: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                dependabot: new DependabotTemplateConfig(generate: true),
                labels: new LabelsTemplateConfig(generate: false)
            ),
            dotNet: new DotnetTemplateConfig(
                globalJson: false,
                jetBrainsDotSettings: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal)
            ),
            cleanup: new CleanupTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal))
        );
    }

    private static void MockRepositoryMetadata(IGitRepository repository, string repoDir, string repoUrl = REPO_URL)
    {
        repository.WorkingDirectory.Returns(repoDir);
        repository.ClonePath.Returns(repoUrl);
        repository.GetDefaultBranch(GitConstants.Upstream).Returns("main");
        repository.HeadRev.Returns("abc123deadbeef");
    }

    private async Task<string> PrepareRepoWithChangeLogAsync()
    {
        string repoDir = Path.Combine(this._tempFolder, "repo");
        Directory.CreateDirectory(repoDir);
        Directory.CreateDirectory(Path.Combine(repoDir, ".github"));
        LibGit2Sharp.Repository.Init(repoDir);
        await File.WriteAllTextAsync(
            path: Path.Combine(repoDir, "CHANGELOG.md"),
            contents: "# Changelog",
            cancellationToken: this.CancellationToken()
        );

        return repoDir;
    }

    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    private void MockTrackingHash(string trackingHash)
    {
        this._trackingHashGenerator.GenerateTrackingHashAsync(
                repoContext: Arg.Any<RepoContext>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(trackingHash);
    }

    private void MockDependabotUpdateContext(string repoDir, string dependabotContent)
    {
        this._templateConfigLoader.LoadConfigAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(DependabotEnabledTemplateConfig());

        this._dotNetFilesDetector.FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>())
            .Returns(new DotNetFiles(SourceDirectory: repoDir, Solutions: [], Projects: []));

        this._dependaBotConfigBuilder.BuildDependabotConfigAsync(
                repoContext: Arg.Any<RepoContext>(),
                templateFolder: Arg.Any<string>(),
                dotNetFiles: Arg.Any<DotNetFiles>(),
                packages: Arg.Any<IReadOnlyList<PackageUpdate>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(dependabotContent);
    }

    [Fact]
    public async Task BulkUpdateWithMissingDependabotConfigWritesAndCommitsNewConfigAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        const string dependabotContent = "updates: []\n";
        this.MockDependabotUpdateContext(repoDir: repoDir, dependabotContent: dependabotContent);

        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: REPO_URL,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL],
                cancellationToken: this.CancellationToken()
            );

            string dependabotConfigPath = Path.Combine(repoDir, ".github", "dependabot.yml");
            Assert.True(File.Exists(dependabotConfigPath), "Expected dependabot.yml to have been created");
            Assert.Equal(
                dependabotContent,
                await File.ReadAllTextAsync(path: dependabotConfigPath, cancellationToken: this.CancellationToken())
            );
            await repoRepository
                .Received(1)
                .CommitAsync(
                    message: "[Dependabot] Updated configuration",
                    cancellationToken: Arg.Any<CancellationToken>()
                );
            await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
        }
    }

    [Fact]
    public async Task BulkUpdateWithMatchingDependabotConfigDoesNotRewriteOrCommitAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        const string dependabotContent = "updates: []\n";
        this.MockDependabotUpdateContext(repoDir: repoDir, dependabotContent: dependabotContent);
        this.MockTrackingHash(TRACKING_HASH);

        string dependabotConfigPath = Path.Combine(repoDir, ".github", "dependabot.yml");
        await File.WriteAllTextAsync(
            path: dependabotConfigPath,
            contents: dependabotContent,
            cancellationToken: this.CancellationToken()
        );

        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: REPO_URL,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL],
                cancellationToken: this.CancellationToken()
            );

            await repoRepository
                .DidNotReceive()
                .CommitAsync(
                    message: "[Dependabot] Updated configuration",
                    cancellationToken: Arg.Any<CancellationToken>()
                );
            await repoRepository.DidNotReceive().PushAsync(Arg.Any<CancellationToken>());
            this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
        }
    }

    [Fact]
    public async Task BulkUpdateWithNoChangeLogRecordsTrackingHashAsync()
    {
        string repoDir = Path.Combine(this._tempFolder, "repo");
        Directory.CreateDirectory(repoDir);
        LibGit2Sharp.Repository.Init(repoDir);
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: REPO_URL,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL],
                cancellationToken: this.CancellationToken()
            );

            this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
            this._trackingCache.DidNotReceive().Set(repoUrl: Arg.Any<string>(), value: "abc123deadbeef");
        }
    }

    [Fact]
    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    public async Task BulkUpdateWithOneRepoThrowingUnexpectedExceptionContinuesToNextRepoAsync()
    {
        const string secondRepoUrl = "git@github.com:test/test-repo-2.git";

        this._gitRepositoryFactory.OpenOrCloneAsync(
                workDir: Arg.Any<string>(),
                repoUrl: REPO_URL,
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(_ =>
                ValueTask.FromException<IGitRepository>(
                    new InvalidOperationException("Simulated unexpected failure for the first repo")
                )
            );

        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        const string dependabotContent = "updates: []\n";
        this.MockDependabotUpdateContext(repoDir: repoDir, dependabotContent: dependabotContent);

        string dependabotConfigPath = Path.Combine(repoDir, ".github", "dependabot.yml");
        await File.WriteAllTextAsync(
            path: dependabotConfigPath,
            contents: dependabotContent,
            cancellationToken: this.CancellationToken()
        );

        IGitRepository secondRepoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: secondRepoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            secondRepoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: secondRepoUrl,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(secondRepoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL, secondRepoUrl],
                cancellationToken: this.CancellationToken()
            );

            await this
                ._dotNetFilesDetector.Received(1)
                .FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>());
        }
    }

    [Fact]
    public async Task BulkUpdateWithDifferentDependabotConfigRewritesAndCommitsAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        const string dependabotContent = "updates: []\n";
        this.MockDependabotUpdateContext(repoDir: repoDir, dependabotContent: dependabotContent);

        string dependabotConfigPath = Path.Combine(repoDir, ".github", "dependabot.yml");
        await File.WriteAllTextAsync(
            path: dependabotConfigPath,
            contents: "updates: [old]\n",
            cancellationToken: this.CancellationToken()
        );

        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: REPO_URL,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL],
                cancellationToken: this.CancellationToken()
            );

            Assert.Equal(
                dependabotContent,
                await File.ReadAllTextAsync(path: dependabotConfigPath, cancellationToken: this.CancellationToken())
            );
            await repoRepository
                .Received(1)
                .CommitAsync(
                    message: "[Dependabot] Updated configuration",
                    cancellationToken: Arg.Any<CancellationToken>()
                );
            await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
        }
    }

    [SuppressMessage(
        category: "Style",
        checkId: "IDE0028: Collection initialization can be simplified",
        Justification = "A collection expression cannot pass an IEqualityComparer to the Dictionary constructor; simplifying would silently drop Ordinal and change lookup semantics"
    )]
    private static TemplateConfig GlobalJsonEnabledTemplateConfig()
    {
        return new TemplateConfig(
            general: new GeneralTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal)),
            gitHub: new GitHubTemplateConfig(
                issueTemplates: false,
                pullRequestTemplates: false,
                actions: false,
                linters: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                dependabot: new DependabotTemplateConfig(generate: false),
                labels: new LabelsTemplateConfig(generate: false)
            ),
            dotNet: new DotnetTemplateConfig(
                globalJson: true,
                jetBrainsDotSettings: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal)
            ),
            cleanup: new CleanupTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal))
        );
    }

    [Fact]
    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    public async Task BulkUpdateWithChangedGlobalJsonRecordsTrackingHashAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        string repoGlobalJson = Path.Combine(repoDir, "global.json");
        await File.WriteAllTextAsync(path: repoGlobalJson, contents: "{}", cancellationToken: this.CancellationToken());

        this._templateConfigLoader.LoadConfigAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(GlobalJsonEnabledTemplateConfig());

        this._dotNetFilesDetector.FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>())
            .Returns(
                new DotNetFiles(SourceDirectory: repoDir, Solutions: [Path.Combine(repoDir, "test.sln")], Projects: [])
            );

        this._fileUpdater.UpdateFileAsync(
                repoContext: Arg.Any<RepoContext>(),
                copyInstruction: Arg.Is<CopyInstruction>(c =>
                    StringComparer.Ordinal.Equals(x: c.TargetFileName, y: repoGlobalJson)
                ),
                changelogUpdate: Arg.Any<Func<CancellationToken, ValueTask>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(true);

        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: REPO_URL,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL],
                cancellationToken: this.CancellationToken()
            );

            await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
            this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
            this._trackingCache.DidNotReceive().Set(repoUrl: Arg.Any<string>(), value: "abc123deadbeef");
        }
    }

    private static async ValueTask<bool> InvokeChangelogUpdateAsync(
        Func<CancellationToken, ValueTask> changelogUpdate,
        CancellationToken cancellationToken
    )
    {
        await changelogUpdate(cancellationToken);

        return true;
    }

    [Theory]
    [InlineData(REPO_URL, 1)]
    [InlineData(TEMPLATE_REPO_URL, 0)]
    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0051: Method is too long",
        Justification = "Unit Test"
    )]
    public async Task BulkUpdateWithChangedGlobalJsonOnlyWritesChangelogForNonTemplateReposAsync(
        string repoUrl,
        int expectedChangelogWrites
    )
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        string repoGlobalJson = Path.Combine(repoDir, "global.json");
        await File.WriteAllTextAsync(path: repoGlobalJson, contents: "{}", cancellationToken: this.CancellationToken());

        this._templateConfigLoader.LoadConfigAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(GlobalJsonEnabledTemplateConfig());

        this._dotNetFilesDetector.FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>())
            .Returns(
                new DotNetFiles(SourceDirectory: repoDir, Solutions: [Path.Combine(repoDir, "test.sln")], Projects: [])
            );

        this._fileUpdater.UpdateFileAsync(
                repoContext: Arg.Any<RepoContext>(),
                copyInstruction: Arg.Is<CopyInstruction>(c =>
                    StringComparer.Ordinal.Equals(x: c.TargetFileName, y: repoGlobalJson)
                ),
                changelogUpdate: Arg.Any<Func<CancellationToken, ValueTask>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(callInfo =>
                InvokeChangelogUpdateAsync(
                    changelogUpdate: callInfo.ArgAt<Func<CancellationToken, ValueTask>>(2),
                    cancellationToken: callInfo.ArgAt<CancellationToken>(3)
                )
            );

        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir, repoUrl: repoUrl);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: repoUrl,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [repoUrl],
                cancellationToken: this.CancellationToken()
            );

            await this
                ._changeLogUpdater.Received(expectedChangelogWrites)
                .RemoveEntryAsync(
                    changeLogFileName: Arg.Any<string>(),
                    language: Arg.Any<ChangeLogLanguage>(),
                    type: Arg.Any<string>(),
                    message: Arg.Any<string>(),
                    cancellationToken: Arg.Any<CancellationToken>()
                );
            await this
                ._changeLogUpdater.Received(expectedChangelogWrites)
                .AddEntryAsync(
                    changeLogFileName: Arg.Any<string>(),
                    language: Arg.Any<ChangeLogLanguage>(),
                    type: Arg.Any<string>(),
                    message: Arg.Any<string>(),
                    cancellationToken: Arg.Any<CancellationToken>()
                );
            await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
        }
    }

    private async Task<string> PrepareRepoWithSourceFolderAsync(bool withGlobalJson)
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        string sourceDir = Path.Combine(repoDir, "src");
        Directory.CreateDirectory(sourceDir);

        if (withGlobalJson)
        {
            await File.WriteAllTextAsync(
                path: Path.Combine(sourceDir, "global.json"),
                contents: "{}",
                cancellationToken: this.CancellationToken()
            );
        }

        return repoDir;
    }

    private void MockTemplateConfig(TemplateConfig templateConfig)
    {
        this._templateConfigLoader.LoadConfigAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(templateConfig);
    }

    private void MockDotNetFiles(string repoDir, in DotNetFiles dotNetFiles)
    {
        this._dotNetFilesDetector.FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>())
            .Returns(dotNetFiles);
    }

    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    private void MockGlobalJsonUpdateRunningChangelogUpdate(string repoGlobalJson)
    {
        this._fileUpdater.UpdateFileAsync(
                repoContext: Arg.Any<RepoContext>(),
                copyInstruction: Arg.Is<CopyInstruction>(c =>
                    StringComparer.Ordinal.Equals(x: c.TargetFileName, y: repoGlobalJson)
                ),
                changelogUpdate: Arg.Any<Func<CancellationToken, ValueTask>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(callInfo =>
                InvokeChangelogUpdateAsync(
                    changelogUpdate: callInfo.ArgAt<Func<CancellationToken, ValueTask>>(2),
                    cancellationToken: callInfo.ArgAt<CancellationToken>(3)
                )
            );
    }

    private async Task<IGitRepository> UpdateSingleRepoAsync(string repoDir)
    {
        IGitRepository repoRepository = GetSubstitute<IGitRepository>();
        MockRepositoryMetadata(repository: repoRepository, repoDir: repoDir);

        using (LibGit2Sharp.Repository realRepo = new(repoDir))
        {
            repoRepository.Active.Returns(realRepo);

            this._gitRepositoryFactory.OpenOrCloneAsync(
                    workDir: Arg.Any<string>(),
                    repoUrl: REPO_URL,
                    cancellationToken: Arg.Any<CancellationToken>()
                )
                .Returns(repoRepository);

            await this._bulkTemplateUpdater.BulkUpdateAsync(
                templateRepository: "git@github.com:template/repo.git",
                trackingFileName: string.Empty,
                packagesFileName: "/packages.json",
                workFolder: this._tempFolder,
                templateConfigFileName: "/template.json",
                releaseConfigFileName: "/release.json",
                repositories: [REPO_URL],
                cancellationToken: this.CancellationToken()
            );
        }

        return repoRepository;
    }

    private async Task AssertNoBuildAsync()
    {
        await this
            ._dotNetSolutionCheck.DidNotReceive()
            .PreCheckAsync(
                solutions: Arg.Any<IReadOnlyList<string>>(),
                repositoryDotNetSettings: Arg.Any<DotNetVersionSettings>(),
                templateDotNetSettings: Arg.Any<DotNetVersionSettings>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
        await this
            ._dotNetBuild.DidNotReceive()
            .BuildAsync(buildContext: Arg.Any<BuildContext>(), cancellationToken: Arg.Any<CancellationToken>());
    }

    private async Task AssertNoFileUpdatesAsync()
    {
        await this
            ._fileUpdater.DidNotReceive()
            .UpdateFileAsync(
                repoContext: Arg.Any<RepoContext>(),
                copyInstruction: Arg.Any<CopyInstruction>(),
                changelogUpdate: Arg.Any<Func<CancellationToken, ValueTask>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task BulkUpdateWithNoSolutionAndSrcGlobalJsonUpdatesGlobalJsonWithoutBuildingAsync()
    {
        string repoDir = await this.PrepareRepoWithSourceFolderAsync(withGlobalJson: true);
        string sourceDir = Path.Combine(repoDir, "src");
        string repoGlobalJson = Path.Combine(sourceDir, "global.json");
        string templateGlobalJson = Path.Combine(this._tempFolder, "src", "global.json");

        this.MockTemplateConfig(GlobalJsonEnabledTemplateConfig());
        this.MockDotNetFiles(
            repoDir: repoDir,
            new DotNetFiles(SourceDirectory: sourceDir, Solutions: [], Projects: [])
        );
        this.MockGlobalJsonUpdateRunningChangelogUpdate(repoGlobalJson);
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await this
            ._fileUpdater.Received(1)
            .UpdateFileAsync(
                repoContext: Arg.Any<RepoContext>(),
                copyInstruction: Arg.Is<CopyInstruction>(c =>
                    StringComparer.Ordinal.Equals(x: c.SourceFileName, y: templateGlobalJson)
                    && StringComparer.Ordinal.Equals(x: c.TargetFileName, y: repoGlobalJson)
                ),
                changelogUpdate: Arg.Any<Func<CancellationToken, ValueTask>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
        await this
            ._changeLogUpdater.Received(1)
            .AddEntryAsync(
                changeLogFileName: Arg.Any<string>(),
                language: Arg.Any<ChangeLogLanguage>(),
                type: Arg.Any<string>(),
                message: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
        await this.AssertNoBuildAsync();
        await repoRepository
            .DidNotReceive()
            .CreateBranchAsync(branchName: Arg.Any<string>(), cancellationToken: Arg.Any<CancellationToken>());
        await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
        this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
    }

    [Fact]
    public async Task BulkUpdateWithNoSolutionAndNoGlobalJsonDoesNotUpdateGlobalJsonAsync()
    {
        string repoDir = await this.PrepareRepoWithSourceFolderAsync(withGlobalJson: false);

        this.MockTemplateConfig(GlobalJsonEnabledTemplateConfig());
        this.MockDotNetFiles(
            repoDir: repoDir,
            new DotNetFiles(SourceDirectory: Path.Combine(repoDir, "src"), Solutions: [], Projects: [])
        );
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await this.AssertNoFileUpdatesAsync();
        await this.AssertNoBuildAsync();
        await repoRepository.DidNotReceive().PushAsync(Arg.Any<CancellationToken>());
        this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
    }

    [Fact]
    public async Task BulkUpdateWithNoSolutionAndGlobalJsonDisabledDoesNotUpdateGlobalJsonAsync()
    {
        string repoDir = await this.PrepareRepoWithSourceFolderAsync(withGlobalJson: true);

        this.MockDotNetFiles(
            repoDir: repoDir,
            new DotNetFiles(SourceDirectory: Path.Combine(repoDir, "src"), Solutions: [], Projects: [])
        );
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await this.AssertNoFileUpdatesAsync();
        await repoRepository.DidNotReceive().PushAsync(Arg.Any<CancellationToken>());
        this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
    }

    [Fact]
    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    public async Task BulkUpdateWithSolutionUpdatesGlobalJsonOnceAndBuildsAsync()
    {
        string repoDir = await this.PrepareRepoWithSourceFolderAsync(withGlobalJson: true);
        string sourceDir = Path.Combine(repoDir, "src");
        string repoGlobalJson = Path.Combine(sourceDir, "global.json");

        this.MockTemplateConfig(GlobalJsonEnabledTemplateConfig());
        this.MockDotNetFiles(
            repoDir: repoDir,
            new DotNetFiles(
                SourceDirectory: sourceDir,
                Solutions: [Path.Combine(sourceDir, "test.sln")],
                Projects: [Path.Combine(sourceDir, "test.csproj")]
            )
        );
        this._dotNetBuild.LoadBuildSettingsAsync(
                projects: Arg.Any<IReadOnlyList<string>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(new BuildSettings(PublishableProjects: [], PackableProjects: [], Framework: null));
        this.MockGlobalJsonUpdateRunningChangelogUpdate(repoGlobalJson);
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
        await this
            ._fileUpdater.Received(1)
            .UpdateFileAsync(
                repoContext: Arg.Any<RepoContext>(),
                copyInstruction: Arg.Is<CopyInstruction>(c =>
                    StringComparer.Ordinal.Equals(x: c.TargetFileName, y: repoGlobalJson)
                ),
                changelogUpdate: Arg.Any<Func<CancellationToken, ValueTask>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
        await this
            ._dotNetSolutionCheck.Received(1)
            .PreCheckAsync(
                solutions: Arg.Any<IReadOnlyList<string>>(),
                repositoryDotNetSettings: Arg.Any<DotNetVersionSettings>(),
                templateDotNetSettings: Arg.Any<DotNetVersionSettings>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
        await this
            ._dotNetBuild.Received(1)
            .BuildAsync(buildContext: Arg.Any<BuildContext>(), cancellationToken: Arg.Any<CancellationToken>());
    }

    [SuppressMessage(
        category: "Style",
        checkId: "IDE0028: Collection initialization can be simplified",
        Justification = "A collection expression cannot pass an IEqualityComparer to the Dictionary constructor; simplifying would silently drop Ordinal and change lookup semantics"
    )]
    private static TemplateConfig CleanupEnabledTemplateConfig()
    {
        return new TemplateConfig(
            general: new GeneralTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal)),
            gitHub: new GitHubTemplateConfig(
                issueTemplates: false,
                pullRequestTemplates: false,
                actions: false,
                linters: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                dependabot: new DependabotTemplateConfig(generate: false),
                labels: new LabelsTemplateConfig(generate: false)
            ),
            dotNet: new DotnetTemplateConfig(
                globalJson: false,
                jetBrainsDotSettings: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal)
            ),
            cleanup: new CleanupTemplateConfig(
                files: new Dictionary<string, string>(StringComparer.Ordinal) { [CLEANUP_FILE_NAME] = "chore" }
            )
        );
    }

    private async Task<string> WriteCleanupFileAsync(string repoDir)
    {
        string cleanupFile = Path.Combine(repoDir, CLEANUP_FILE_NAME);
        await File.WriteAllTextAsync(
            path: cleanupFile,
            contents: "obsolete",
            cancellationToken: this.CancellationToken()
        );

        return cleanupFile;
    }

    private static async Task AssertCleanupFileRemovedAsync(IGitRepository repoRepository, string cleanupFile)
    {
        Assert.False(File.Exists(cleanupFile), "Expected the cleanup file to have been removed");
        await repoRepository
            .Received(1)
            .CommitAsync(message: CLEANUP_COMMIT_MESSAGE, cancellationToken: Arg.Any<CancellationToken>());
        await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
        await repoRepository
            .Received(1)
            .ResetToDefaultBranchAsync(
                upstream: GitConstants.Upstream,
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    public async Task BulkUpdateWithCleanupFileRemovesItEvenWhenLaterStepThrowsAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        string cleanupFile = await this.WriteCleanupFileAsync(repoDir);

        this.MockTemplateConfig(CleanupEnabledTemplateConfig());
        this._dotNetFilesDetector.FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>())
            .Returns(_ =>
                ValueTask.FromException<DotNetFiles>(
                    new InvalidOperationException("Simulated failure in a later update step")
                )
            );

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await this
            ._dotNetFilesDetector.Received(1)
            .FindAsync(baseFolder: repoDir, cancellationToken: Arg.Any<CancellationToken>());
        await AssertCleanupFileRemovedAsync(repoRepository: repoRepository, cleanupFile: cleanupFile);
    }

    [Fact]
    public async Task BulkUpdateWithNoChangeLogStillRemovesCleanupFileAsync()
    {
        string repoDir = Path.Combine(this._tempFolder, "repo");
        Directory.CreateDirectory(repoDir);
        LibGit2Sharp.Repository.Init(repoDir);
        string cleanupFile = await this.WriteCleanupFileAsync(repoDir);

        this.MockTemplateConfig(CleanupEnabledTemplateConfig());
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await AssertCleanupFileRemovedAsync(repoRepository: repoRepository, cleanupFile: cleanupFile);
        await this
            ._dotNetFilesDetector.DidNotReceive()
            .FindAsync(baseFolder: Arg.Any<string>(), cancellationToken: Arg.Any<CancellationToken>());
        this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
    }

    [Fact]
    public async Task BulkUpdateWithCleanupFileAbsentDoesNotCommitRemovalAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();

        this.MockTemplateConfig(CleanupEnabledTemplateConfig());
        this.MockDotNetFiles(repoDir: repoDir, new DotNetFiles(SourceDirectory: repoDir, Solutions: [], Projects: []));
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await repoRepository
            .DidNotReceive()
            .CommitAsync(message: CLEANUP_COMMIT_MESSAGE, cancellationToken: Arg.Any<CancellationToken>());
        await repoRepository.DidNotReceive().PushAsync(Arg.Any<CancellationToken>());
        this._trackingCache.Received(1).Set(repoUrl: REPO_URL, value: TRACKING_HASH);
    }

    [SuppressMessage(
        category: "Style",
        checkId: "IDE0028: Collection initialization can be simplified",
        Justification = "A collection expression cannot pass an IEqualityComparer to the Dictionary constructor; simplifying would silently drop Ordinal and change lookup semantics"
    )]
    private static TemplateConfig MirrorFolderTemplateConfig()
    {
        return new TemplateConfig(
            general: new GeneralTemplateConfig(
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                mirrorFolders: new Dictionary<string, string>(StringComparer.Ordinal) { ["mirror"] = "Mirror" }
            ),
            gitHub: new GitHubTemplateConfig(
                issueTemplates: false,
                pullRequestTemplates: false,
                actions: false,
                linters: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal),
                dependabot: new DependabotTemplateConfig(generate: false),
                labels: new LabelsTemplateConfig(generate: false)
            ),
            dotNet: new DotnetTemplateConfig(
                globalJson: false,
                jetBrainsDotSettings: false,
                files: new Dictionary<string, string>(StringComparer.Ordinal)
            ),
            cleanup: new CleanupTemplateConfig(files: new Dictionary<string, string>(StringComparer.Ordinal))
        );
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

    [Fact]
    public async Task BulkUpdateWithMirrorFolderRemovesFilesNotInTemplateAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        await this.WriteFileAsync(baseFolder: this._tempFolder, relativePath: "mirror/kept.md");
        await this.WriteFileAsync(baseFolder: repoDir, relativePath: "mirror/kept.md");
        await this.WriteFileAsync(baseFolder: repoDir, relativePath: "mirror/old/orphan.md");

        this.MockTemplateConfig(MirrorFolderTemplateConfig());
        this.MockDotNetFiles(repoDir: repoDir, new DotNetFiles(SourceDirectory: repoDir, Solutions: [], Projects: []));
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        Assert.False(
            File.Exists(Path.Combine(repoDir, "mirror", "old", "orphan.md")),
            userMessage: "Expected the file missing from the template to have been removed"
        );
        Assert.True(
            File.Exists(Path.Combine(repoDir, "mirror", "kept.md")),
            userMessage: "Expected the file in the template to be kept"
        );
        await repoRepository
            .Received(1)
            .CommitAsync(
                message: "[Mirror] Removed mirror/old/orphan.md",
                cancellationToken: Arg.Any<CancellationToken>()
            );
        await repoRepository.Received(1).PushAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task BulkUpdateWithMirrorFolderMatchingTemplateDoesNotCommitAsync()
    {
        string repoDir = await this.PrepareRepoWithChangeLogAsync();
        await this.WriteFileAsync(baseFolder: this._tempFolder, relativePath: "mirror/kept.md");
        await this.WriteFileAsync(baseFolder: repoDir, relativePath: "mirror/kept.md");

        this.MockTemplateConfig(MirrorFolderTemplateConfig());
        this.MockDotNetFiles(repoDir: repoDir, new DotNetFiles(SourceDirectory: repoDir, Solutions: [], Projects: []));
        this.MockTrackingHash(TRACKING_HASH);

        IGitRepository repoRepository = await this.UpdateSingleRepoAsync(repoDir);

        await repoRepository
            .DidNotReceive()
            .CommitAsync(message: Arg.Any<string>(), cancellationToken: Arg.Any<CancellationToken>());
        await repoRepository.DidNotReceive().PushAsync(Arg.Any<CancellationToken>());
    }
}
