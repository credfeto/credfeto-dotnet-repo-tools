using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.CleanUp.Interfaces;
using Credfeto.DotNet.Repo.Tools.Cmd.Setup;
using Credfeto.DotNet.Repo.Tools.Dependencies;
using Credfeto.DotNet.Repo.Tools.Dependencies.Interfaces;
using Credfeto.DotNet.Repo.Tools.Git.Interfaces;
using Credfeto.DotNet.Repo.Tools.Packages.Interfaces;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Interfaces;
using FunFair.Test.Common;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Cmd.Tests;

// Runs the real command line (parsing, routing, help and exit codes) against substituted services.
public sealed class CommandLineTests : TestBase
{
    private const int SUCCESS = 0;
    private const int ERROR = 1;
    private const int HELP_SHOWN = 129;
    private const int CANCELLED = 130;

    private static readonly char[] ArgumentSeparator = [' '];

    private static readonly string[] ExpectedSources = ["https://a/index.json", "https://b/index.json"];

    private readonly IBulkCodeCleanUp _bulkCodeCleanUp;
    private readonly IBulkDependencyReducer _bulkDependencyReducer;
    private readonly IBulkPackageUpdater _bulkPackageUpdater;
    private readonly IBulkTemplateUpdater _bulkTemplateUpdater;
    private readonly IDependencyReducer _dependencyReducer;
    private readonly IDotNetFilesDetector _dotNetFilesDetector;
    private readonly IGitRepositoryFactory _gitRepositoryFactory;
    private readonly IGitRepositoryListLoader _gitRepositoryListLoader;

    public CommandLineTests()
    {
        this._bulkCodeCleanUp = GetSubstitute<IBulkCodeCleanUp>();
        this._bulkDependencyReducer = GetSubstitute<IBulkDependencyReducer>();
        this._bulkPackageUpdater = GetSubstitute<IBulkPackageUpdater>();
        this._bulkTemplateUpdater = GetSubstitute<IBulkTemplateUpdater>();
        this._dependencyReducer = GetSubstitute<IDependencyReducer>();
        this._dotNetFilesDetector = GetSubstitute<IDotNetFilesDetector>();
        this._gitRepositoryFactory = GetSubstitute<IGitRepositoryFactory>();
        this._gitRepositoryListLoader = GetSubstitute<IGitRepositoryListLoader>();

        this._gitRepositoryListLoader.LoadAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(["https://template.git", "https://repo1.git"]);
        this._gitRepositoryFactory.OpenExisting(Arg.Any<string>()).Returns(GetSubstitute<IGitRepository>());
    }

    [Theory]
    [InlineData(
        "update-packages -r repos.lst -m https://template.git -c cache.json -t tracking -p packages.json -w work -l release.config -s https://a/index.json -s https://b/index.json"
    )]
    [InlineData(
        "update-packages --repositories repos.lst --template https://template.git --cache cache.json --tracking tracking --packages packages.json --work work --release release.config --source https://a/index.json,https://b/index.json"
    )]
    public async Task UpdatePackagesBindsEveryOptionAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.ReceivedRepositoriesFileAsync();
        await this
            ._bulkPackageUpdater.Received(1)
            .BulkUpdateAsync(
                templateRepository: "https://template.git",
                cacheFileName: "cache.json",
                trackingFileName: "tracking",
                packagesFileName: "packages.json",
                workFolder: "work",
                releaseConfigFileName: "release.config",
                additionalNugetSources: Arg.Is<IReadOnlyList<string>>(sources =>
                    sources.SequenceEqual(ExpectedSources, StringComparer.Ordinal)
                ),
                repositories: Arg.Is<IReadOnlyList<string>>(repositories => IsOnlyRepo1(repositories)),
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Fact]
    public async Task UpdatePackagesWithoutOptionalOptionsPassesNoCacheAndNoSourcesAsync()
    {
        CommandLineResult result = await this.RunAsync(
            "update-packages -r repos.lst -m https://template.git -t tracking -p packages.json -w work -l release.config"
        );

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this
            ._bulkPackageUpdater.Received(1)
            .BulkUpdateAsync(
                templateRepository: "https://template.git",
                cacheFileName: null,
                trackingFileName: "tracking",
                packagesFileName: "packages.json",
                workFolder: "work",
                releaseConfigFileName: "release.config",
                additionalNugetSources: Arg.Is<IReadOnlyList<string>>(sources => sources.Count == 0),
                repositories: Arg.Any<IReadOnlyList<string>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Theory]
    [InlineData(
        "update-template -r repos.lst -m https://template.git -c template.config -t tracking -p packages.json -w work -l release.config"
    )]
    [InlineData(
        "update-template --repositories repos.lst --template https://template.git --template-config template.config --tracking tracking --packages packages.json --work work --release release.config"
    )]
    public async Task UpdateTemplateBindsEveryOptionAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.ReceivedRepositoriesFileAsync();
        await this
            ._bulkTemplateUpdater.Received(1)
            .BulkUpdateAsync(
                templateRepository: "https://template.git",
                trackingFileName: "tracking",
                packagesFileName: "packages.json",
                workFolder: "work",
                templateConfigFileName: "template.config",
                releaseConfigFileName: "release.config",
                repositories: Arg.Is<IReadOnlyList<string>>(repositories => IsOnlyRepo1(repositories)),
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Theory]
    [InlineData("code-cleanup -r repos.lst -m https://template.git -t tracking -w work")]
    [InlineData(
        "code-cleanup --repositories repos.lst --template https://template.git --tracking tracking --work work"
    )]
    public async Task CodeCleanupBindsEveryOptionAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.ReceivedRepositoriesFileAsync();
        await this
            ._bulkCodeCleanUp.Received(1)
            .BulkUpdateAsync(
                templateRepository: "https://template.git",
                trackingFileName: "tracking",
                workFolder: "work",
                repositories: Arg.Is<IReadOnlyList<string>>(repositories => IsOnlyRepo1(repositories)),
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Theory]
    [InlineData("reduce-dependencies -r repos.lst -m https://template.git -t tracking -w work")]
    [InlineData(
        "reduce-dependencies --repositories repos.lst --template https://template.git --tracking tracking --work work"
    )]
    public async Task ReduceDependenciesBindsEveryOptionAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.ReceivedRepositoriesFileAsync();
        await this
            ._bulkDependencyReducer.Received(1)
            .BulkUpdateAsync(
                templateRepository: "https://template.git",
                trackingFileName: "tracking",
                workFolder: "work",
                repositories: Arg.Is<IReadOnlyList<string>>(repositories => IsOnlyRepo1(repositories)),
                cancellationToken: Arg.Any<CancellationToken>()
            );
    }

    [Theory]
    [SuppressMessage(
        category: "SmartAnalyzers.CSharpExtensions.Annotations",
        checkId: "CSE007:DisposeObjectsBeforeLosingScope",
        Justification = "NSubstitute call verification does not create a repository"
    )]
    [InlineData("check-dependencies -s source")]
    [InlineData("check-dependencies --source-folder source")]
    [InlineData("check-dependencies --source-folder=source")]
    public async Task CheckDependenciesBindsSourceFolderAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this
            ._dotNetFilesDetector.Received(1)
            .FindAsync(baseFolder: "source", cancellationToken: Arg.Any<CancellationToken>());
        this._gitRepositoryFactory.Received(1).OpenExisting("source");
    }

    [Fact]
    public async Task OptionValueStartingWithAtIsPassedThroughUnchangedAsync()
    {
        CommandLineResult result = await this.RunAsync("check-dependencies -s @source");

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this
            ._dotNetFilesDetector.Received(1)
            .FindAsync(baseFolder: "@source", cancellationToken: Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ArgumentsAfterEndOfOptionsAreNotTreatedAsOptionsAsync()
    {
        CommandLineResult result = await this.RunAsync("check-dependencies -s source -- --help");

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        Assert.Contains(expectedSubstring: "--help", actualString: result.Error, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CancellingACommandExitsWithCancelledAsync()
    {
        using CancellationTokenSource cancellationTokenSource = new();
        await cancellationTokenSource.CancelAsync();
        this._gitRepositoryListLoader.LoadAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns<IReadOnlyList<string>>(call =>
            {
                call.ArgAt<CancellationToken>(1).ThrowIfCancellationRequested();

                return ["https://repo1.git"];
            });

        CommandLineResult result = await this.RunCancellableAsync(
            commandLine: "code-cleanup -r repos.lst -m https://template.git -t tracking -w work",
            cancellationToken: cancellationTokenSource.Token
        );

        Assert.Equal(expected: CANCELLED, actual: result.ExitCode);
    }

    [Fact]
    public async Task ProgramShowsHelpAsync()
    {
        int exitCode = await Program.Main(["--help"]);

        Assert.Equal(expected: HELP_SHOWN, actual: exitCode);
    }

    [Fact]
    public async Task ProgramRunsCommandWithRealServicesAsync()
    {
        string missingFolder = Path.Combine(
            path1: Path.GetTempPath(),
            path2: "updaterepo-missing-" + Guid.NewGuid().ToString("N")
        );

        int exitCode = await Program.Main(["check-dependencies", "--source-folder", missingFolder]);

        Assert.Equal(expected: ERROR, actual: exitCode);
    }

    [Fact]
    public async Task ProgramSelfTestWithRealServicesSucceedsAsync()
    {
        int exitCode = await Program.Main(["--self-test"]);

        Assert.Equal(expected: SUCCESS, actual: exitCode);
    }

    [Fact]
    public async Task SelfTestSucceedsWithoutRunningAnythingAsync()
    {
        CommandLineResult result = await this.RunAsync("--self-test");

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        Assert.Contains(expectedSubstring: "Self test passed", actualString: result.Output, StringComparison.Ordinal);
        Assert.Empty(result.Error);
        await this.ReceivedNoBulkPackageUpdateAsync();
        await this
            ._gitRepositoryListLoader.DidNotReceiveWithAnyArgs()
            .LoadAsync(path: string.Empty, cancellationToken: this.CancellationToken());
    }

    [Fact]
    public async Task SelfTestWithMissingServiceExitsWithErrorAsync()
    {
        await using (StringWriter output = new())
        await using (StringWriter error = new())
        {
            int exitCode = await CommandLineRunner.RunAsync(
                args: ["--self-test"],
                configureServices: static _ => { },
                output: output,
                error: error,
                cancellationToken: this.CancellationToken()
            );

            Assert.Equal(expected: ERROR, actual: exitCode);
            Assert.StartsWith(
                expectedStartString: "Self test failed: ",
                actualString: error.ToString(),
                StringComparison.Ordinal
            );
        }
    }

    [Theory]
    [InlineData("update-packages -r repos.lst -m https://template.git -t t -p p -w w -l l")]
    [InlineData("update-template -r repos.lst -m https://template.git -c c -t t -p p -w w -l l")]
    [InlineData("code-cleanup -r repos.lst -m https://template.git -t t -w w")]
    [InlineData("reduce-dependencies -r repos.lst -m https://template.git -t t -w w")]
    public async Task CommandFailureExitsWithErrorAsync(string commandLine)
    {
        this._gitRepositoryListLoader.LoadAsync(
                path: Arg.Any<string>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns([]);

        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public async Task HelpListsEveryCommandAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: HELP_SHOWN, actual: result.ExitCode);
        AssertContainsAll(
            actual: result.Output,
            "update-packages",
            "update-template",
            "code-cleanup",
            "reduce-dependencies",
            "check-dependencies",
            "--self-test",
            "--help",
            "--version"
        );
    }

    [Fact]
    public async Task NoArgumentsShowsHelpAndSucceedsAsync()
    {
        CommandLineResult result = await this.RunAsync(string.Empty);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        Assert.Contains(expectedSubstring: "update-packages", actualString: result.Output, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CommandHelpListsEveryOptionAsync()
    {
        CommandLineResult result = await this.RunAsync("update-packages --help");

        Assert.Equal(expected: HELP_SHOWN, actual: result.ExitCode);
        AssertContainsAll(
            actual: result.Output,
            "Update all packages in all repositories",
            "-r, --repositories",
            "-m, --template",
            "-c, --cache",
            "-t, --tracking",
            "-p, --packages",
            "-w, --work",
            "-l, --release",
            "-s, --source"
        );
        await this.ReceivedNoBulkPackageUpdateAsync();
    }

    [Theory]
    [InlineData("--help", "  updaterepo [command] [options]")]
    [InlineData("update-packages --help", "  updaterepo update-packages [options]")]
    public async Task HelpUsageShowsTheInstalledCommandNameAsync(string commandLine, string usage)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Contains(
            expected: usage,
            collection: result.Output.Split(Environment.NewLine),
            comparer: StringComparer.Ordinal
        );
    }

    [Fact]
    public async Task VersionShowsTheVersionAsync()
    {
        CommandLineResult result = await this.RunAsync("--version");

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        Assert.Matches(expectedRegexPattern: "^[0-9]+\\.[0-9]+", actualString: result.Output);
    }

    [Theory]
    [InlineData("update-packages", "--repositories --template --tracking --packages --work --release")]
    [InlineData(
        "update-template",
        "--repositories --template --template-config --tracking --packages --work --release"
    )]
    [InlineData("code-cleanup", "--repositories --template --tracking --work")]
    [InlineData("reduce-dependencies", "--repositories --template --tracking --work")]
    [InlineData("check-dependencies", "--source-folder")]
    public async Task EachMissingRequiredOptionIsReportedAsync(string command, string requiredOptions)
    {
        CommandLineResult result = await this.RunAsync(command);

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        AssertContainsAll(
            actual: result.Error,
            [.. requiredOptions.Split(ArgumentSeparator).Select(option => $"'{option}'")]
        );
    }

    [Theory]
    [InlineData("no-such-command")]
    [InlineData("--bogus")]
    [InlineData("--self-test extra")]
    [InlineData("--self-test check-dependencies -s source")]
    [InlineData("update-packages")]
    [InlineData("update-packages -r repos.lst")]
    [InlineData("check-dependencies -s")]
    [InlineData("check-dependencies -s source --bogus 1")]
    [InlineData("check-dependencies -s source -s other")]
    [InlineData("check-dependencies --SOURCE-FOLDER source")]
    [InlineData("check-dependencies --version")]
    public async Task BadArgumentsExitWithErrorWithoutRunningAnythingAsync(string commandLine)
    {
        CommandLineResult result = await this.RunAsync(commandLine);

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        Assert.NotEmpty(result.Error);
        await this.ReceivedNoBulkPackageUpdateAsync();
        await this
            ._dotNetFilesDetector.DidNotReceiveWithAnyArgs()
            .FindAsync(baseFolder: string.Empty, cancellationToken: this.CancellationToken());
    }

    private ValueTask<IReadOnlyList<string>> ReceivedRepositoriesFileAsync()
    {
        return this
            ._gitRepositoryListLoader.Received(1)
            .LoadAsync(path: "repos.lst", cancellationToken: Arg.Any<CancellationToken>());
    }

    private ValueTask ReceivedNoBulkPackageUpdateAsync()
    {
        return this
            ._bulkPackageUpdater.DidNotReceiveWithAnyArgs()
            .BulkUpdateAsync(
                templateRepository: string.Empty,
                cacheFileName: null,
                trackingFileName: string.Empty,
                packagesFileName: string.Empty,
                workFolder: string.Empty,
                releaseConfigFileName: string.Empty,
                additionalNugetSources: [],
                repositories: [],
                cancellationToken: default
            );
    }

    private static bool IsOnlyRepo1(IReadOnlyList<string> repositories)
    {
        return repositories is [{ } single] && StringComparer.Ordinal.Equals(x: single, y: "https://repo1.git");
    }

    private static void AssertContainsAll(string actual, params IReadOnlyList<string> expected)
    {
        Assert.All(collection: expected, action: text =>
            Assert.Contains(expectedSubstring: text, actualString: actual, StringComparison.Ordinal)
        );
    }

    private Task<CommandLineResult> RunAsync(string commandLine)
    {
        return this.RunCancellableAsync(commandLine: commandLine, cancellationToken: this.CancellationToken());
    }

    private async Task<CommandLineResult> RunCancellableAsync(string commandLine, CancellationToken cancellationToken)
    {
        string[] args = commandLine.Split(ArgumentSeparator, StringSplitOptions.RemoveEmptyEntries);

        await using (StringWriter output = new())
        await using (StringWriter error = new())
        {
            int exitCode = await CommandLineRunner.RunAsync(
                args: args,
                configureServices: this.RegisterSubstitutes,
                output: output,
                error: error,
                cancellationToken: cancellationToken
            );

            return new(ExitCode: exitCode, Output: output.ToString(), Error: error.ToString());
        }
    }

    private void RegisterSubstitutes(IServiceCollection services)
    {
        services
            .AddSingleton(this._bulkCodeCleanUp)
            .AddSingleton(this._bulkDependencyReducer)
            .AddSingleton(this._bulkPackageUpdater)
            .AddSingleton(this._bulkTemplateUpdater)
            .AddSingleton(this._dependencyReducer)
            .AddSingleton(this._dotNetFilesDetector)
            .AddSingleton(this._gitRepositoryFactory)
            .AddSingleton(this._gitRepositoryListLoader);
    }

    [DebuggerDisplay("{ExitCode}")]
    private sealed record CommandLineResult(int ExitCode, string Output, string Error);
}
