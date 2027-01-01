using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.Build.Services;
using Credfeto.DotNet.Repo.Tools.DotNet.Interfaces;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Services;

[Collection(IntegrationTestCollections.DotNetSdk)]
public sealed class DotNetSolutionCheckIntegrationTests : LoggingFolderCleanupTestBase
{
    private static readonly DotNetVersionSettings MatchingSdk = new(
        SdkVersion: Fixtures.SdkVersion,
        AllowPreRelease: false
    );

    private static readonly DotNetVersionSettings DifferentSdk = new(SdkVersion: "11.0.100", AllowPreRelease: false);

    private readonly IDotNetSolutionCheck _dotNetSolutionCheck;
    private readonly CapturingLogger<DotNetSolutionCheck> _logger;

    public DotNetSolutionCheckIntegrationTests(ITestOutputHelper output)
        : base(output)
    {
        this._logger = new(output);
        this._dotNetSolutionCheck = new DotNetSolutionCheck(
            serviceProviderFactory: new TestServiceProviderFactory(),
            logger: this._logger
        );
    }

    [Fact]
    public async Task PreCheckPassesForCleanSolutionAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string solution = await this.WriteSolutionAsync(cancellationToken);

        await this._dotNetSolutionCheck.PreCheckAsync(
            solutions: [solution],
            repositoryDotNetSettings: MatchingSdk,
            templateDotNetSettings: MatchingSdk,
            cancellationToken: cancellationToken
        );
    }

    [Fact]
    public async Task ReleaseCheckPassesForCleanSolutionAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string solution = await this.WriteSolutionAsync(cancellationToken);

        await this._dotNetSolutionCheck.ReleaseCheckAsync(
            solutions: [solution],
            repositoryDotNetSettings: MatchingSdk,
            cancellationToken: cancellationToken
        );
    }

    [Fact]
    public async Task PreCheckFailsForSolutionWithOrphanedProjectAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string solution = await this.WriteSolutionAsync(cancellationToken);
        await this.WriteStrayProjectAsync(cancellationToken);

        SolutionCheckFailedException exception = await Assert.ThrowsAsync<SolutionCheckFailedException>(() =>
            this
                ._dotNetSolutionCheck.PreCheckAsync(
                    solutions: [solution],
                    repositoryDotNetSettings: MatchingSdk,
                    templateDotNetSettings: MatchingSdk,
                    cancellationToken: cancellationToken
                )
                .AsTask()
        );

        Assert.Equal(expected: "Pre-Check " + solution, actual: exception.Message);
    }

    [Fact]
    public async Task ReleaseCheckFailsForSolutionWithOrphanedProjectAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string solution = await this.WriteSolutionAsync(cancellationToken);
        await this.WriteStrayProjectAsync(cancellationToken);

        SolutionCheckFailedException exception = await Assert.ThrowsAsync<SolutionCheckFailedException>(() =>
            this
                ._dotNetSolutionCheck.ReleaseCheckAsync(
                    solutions: [solution],
                    repositoryDotNetSettings: MatchingSdk,
                    cancellationToken: cancellationToken
                )
                .AsTask()
        );

        Assert.Equal(expected: "Release " + solution, actual: exception.Message);
    }

    [Fact]
    public async Task ReleaseCheckFailsWhenGlobalJsonSdkDoesNotMatchAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string solution = await this.WriteSolutionAsync(cancellationToken);

        SolutionCheckFailedException exception = await Assert.ThrowsAsync<SolutionCheckFailedException>(() =>
            this
                ._dotNetSolutionCheck.ReleaseCheckAsync(
                    solutions: [solution],
                    repositoryDotNetSettings: DifferentSdk,
                    cancellationToken: cancellationToken
                )
                .AsTask()
        );

        Assert.Equal(expected: "Release " + solution, actual: exception.Message);
    }

    [Theory]
    // Sort order: alphabetical
    [InlineData("SecurityCodeScan.VS2019")]
    [InlineData("SourceLink.Create.CommandLine")]
    public async Task PreCheckReportsObsoletePackageOnlyWhenReferencedAsync(string packageId)
    {
        CancellationToken cancellationToken = this.CancellationToken();

        IReadOnlyList<string> errorsWithoutPackage = await this.PreCheckProjectAsync(
            project: Fixtures.Project,
            cancellationToken: cancellationToken
        );
        IReadOnlyList<string> errorsWithPackage = await this.PreCheckProjectAsync(
            project: AddPackageReference(packageId),
            cancellationToken: cancellationToken
        );

        Assert.DoesNotContain(errorsWithoutPackage, error => error.Contains(packageId, StringComparison.Ordinal));
        Assert.Contains(errorsWithPackage, error =>
            error.Contains($"References obsoleted package {packageId} ", StringComparison.Ordinal)
        );
    }

    private static string AddPackageReference(string packageId)
    {
        return Fixtures.Project.Replace(
            oldValue: "</Project>",
            newValue: $"""
              <ItemGroup>
                <PackageReference Include="{packageId}" Version="1.0.0" PrivateAssets="All" ExcludeAssets="runtime" />
              </ItemGroup>
            </Project>
            """,
            comparisonType: StringComparison.Ordinal
        );
    }

    // The fixture project breaks other rules too, so the check always fails and only its errors say which packages it objects to
    private async ValueTask<IReadOnlyList<string>> PreCheckProjectAsync(
        string project,
        CancellationToken cancellationToken
    )
    {
        int previousErrors = this._logger.MessagesAt(LogLevel.Error).Count;

        await this.WriteSolutionAsync(cancellationToken);
        await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.ProjectFileName,
            content: project,
            cancellationToken: cancellationToken
        );
        string solution = await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.SolutionFileName,
            content: Fixtures.SolutionWithProject,
            cancellationToken: cancellationToken
        );

        await Assert.ThrowsAsync<SolutionCheckFailedException>(() =>
            this
                ._dotNetSolutionCheck.PreCheckAsync(
                    solutions: [solution],
                    repositoryDotNetSettings: MatchingSdk,
                    templateDotNetSettings: MatchingSdk,
                    cancellationToken: cancellationToken
                )
                .AsTask()
        );

        return [.. this._logger.MessagesAt(LogLevel.Error).Skip(previousErrors)];
    }

    private async ValueTask<string> WriteSolutionAsync(CancellationToken cancellationToken)
    {
        await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.GlobalJsonFileName,
            content: Fixtures.GlobalJson,
            cancellationToken: cancellationToken
        );

        return await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.SolutionFileName,
            content: Fixtures.EmptySolution,
            cancellationToken: cancellationToken
        );
    }

    private ValueTask<string> WriteStrayProjectAsync(CancellationToken cancellationToken)
    {
        return FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.StrayProjectFileName,
            content: Fixtures.EmptyMsBuildProject,
            cancellationToken: cancellationToken
        );
    }
}
