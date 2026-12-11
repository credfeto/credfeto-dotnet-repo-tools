using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.Build.Services;
using Credfeto.DotNet.Repo.Tools.DotNet.Interfaces;
using FunFair.Test.Common;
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

    public DotNetSolutionCheckIntegrationTests(ITestOutputHelper output)
        : base(output)
    {
        this._dotNetSolutionCheck = new DotNetSolutionCheck(
            serviceProviderFactory: new TestServiceProviderFactory(),
            logger: this.GetTypedLogger<DotNetSolutionCheck>()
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
