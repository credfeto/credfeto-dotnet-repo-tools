using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces.Exceptions;
using Credfeto.DotNet.Repo.Tools.Build.Services;
using FunFair.BuildCheck.Interfaces;
using FunFair.Test.Common;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Services;

[Collection(IntegrationTestCollections.DotNetSdk)]
public sealed class DotNetBuildIntegrationTests : LoggingFolderCleanupTestBase
{
    private readonly IDotNetBuild _dotNetBuild;
    private readonly CapturingLogger<DotNetBuild> _logger;

    public DotNetBuildIntegrationTests(ITestOutputHelper output)
        : base(output)
    {
        this._logger = new(output);
        this._dotNetBuild = new DotNetBuild(projectLoader: GetSubstitute<IProjectXmlLoader>(), logger: this._logger);
    }

    [Fact]
    public async Task BuildProjectThatCompilesProducesAssemblyAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string projectFileName = await this.WriteProjectAsync(
            source: Fixtures.CompilingSource,
            cancellationToken: cancellationToken
        );

        await this._dotNetBuild.BuildAsync(
            projectFileName: projectFileName,
            buildContext: this.CreateBuildContext(preRelease: false),
            cancellationToken: cancellationToken
        );

        string assembly = Path.Combine(this.TempFolder, "bin", "Release", "net11.0", "Fixture.dll");
        Assert.True(condition: File.Exists(assembly), userMessage: "Build should have produced the assembly");
        Assert.Empty(this._logger.MessagesAt(LogLevel.Error));
    }

    [Fact]
    public async Task BuildProjectStopsBuildServerBeforeAndAfterBuildingAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string projectFileName = await this.WriteProjectAsync(
            source: Fixtures.CompilingSource,
            cancellationToken: cancellationToken
        );

        await this._dotNetBuild.BuildAsync(
            projectFileName: projectFileName,
            buildContext: this.CreateBuildContext(preRelease: false),
            cancellationToken: cancellationToken
        );

        IReadOnlyList<string> messages = this._logger.MessagesAt(LogLevel.Information);
        Assert.Equal(
            expected: 2,
            actual: messages.Count(message => StringComparer.Ordinal.Equals(x: message, y: "Stopped build server"))
        );
    }

    [Fact]
    public async Task BuildProjectThatDoesNotCompileThrowsAndLogsCompilerErrorsAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string projectFileName = await this.WriteProjectAsync(
            source: Fixtures.NonCompilingSource,
            cancellationToken: cancellationToken
        );

        await Assert.ThrowsAsync<DotNetBuildErrorException>(() =>
            this
                ._dotNetBuild.BuildAsync(
                    projectFileName: projectFileName,
                    buildContext: this.CreateBuildContext(preRelease: false),
                    cancellationToken: cancellationToken
                )
                .AsTask()
        );

        IReadOnlyList<string> errors = this._logger.MessagesAt(LogLevel.Error);
        Assert.Contains(errors, error => error.StartsWith("build ", StringComparison.Ordinal));
        Assert.Contains(errors, error => error.Contains("CS0103", StringComparison.Ordinal));
    }

    [Fact]
    public async Task BuildProjectAppliesReleaseRuleSettingsDuringBuildAndRestoresRuleSetAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string projectFileName = await this.WriteProjectAsync(
            source: Fixtures.CompilingSource,
            cancellationToken: cancellationToken
        );
        string ruleSetFileName = await this.WriteRuleSetFilesAsync(cancellationToken);
        byte[] originalRuleSet = await File.ReadAllBytesAsync(
            path: ruleSetFileName,
            cancellationToken: cancellationToken
        );

        await this._dotNetBuild.BuildAsync(
            projectFileName: projectFileName,
            buildContext: this.CreateBuildContext(preRelease: false),
            cancellationToken: cancellationToken
        );

        string actionDuringBuild = await this.ReadRuleActionDuringBuildAsync(cancellationToken);
        Assert.Equal(expected: Fixtures.RuleSetOverriddenAction, actual: actionDuringBuild);

        byte[] ruleSetAfterBuild = await File.ReadAllBytesAsync(
            path: ruleSetFileName,
            cancellationToken: cancellationToken
        );
        Assert.Equal(expected: originalRuleSet, actual: ruleSetAfterBuild);
    }

    [Fact]
    public async Task BuildProjectInPreReleaseModeIgnoresReleaseRuleSettingsAsync()
    {
        CancellationToken cancellationToken = this.CancellationToken();

        string projectFileName = await this.WriteProjectAsync(
            source: Fixtures.CompilingSource,
            cancellationToken: cancellationToken
        );
        await this.WriteRuleSetFilesAsync(cancellationToken);

        await this._dotNetBuild.BuildAsync(
            projectFileName: projectFileName,
            buildContext: this.CreateBuildContext(preRelease: true),
            cancellationToken: cancellationToken
        );

        string actionDuringBuild = await this.ReadRuleActionDuringBuildAsync(cancellationToken);
        Assert.Equal(expected: Fixtures.RuleSetOriginalAction, actual: actionDuringBuild);
    }

    private BuildContext CreateBuildContext(bool preRelease)
    {
        return new(
            SourceDirectory: this.TempFolder,
            BuildSettings: new(PublishableProjects: [], PackableProjects: [], Framework: null),
            BuildOverride: new(PreRelease: preRelease)
        );
    }

    private async ValueTask<string> WriteProjectAsync(string source, CancellationToken cancellationToken)
    {
        await FixtureWriter.WriteIsolationFilesAsync(folder: this.TempFolder, cancellationToken: cancellationToken);
        await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.SourceFileName,
            content: source,
            cancellationToken: cancellationToken
        );

        return await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.ProjectFileName,
            content: Fixtures.Project,
            cancellationToken: cancellationToken
        );
    }

    private async ValueTask<string> WriteRuleSetFilesAsync(CancellationToken cancellationToken)
    {
        await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.ReleaseRuleSettingsFileName,
            content: Fixtures.ReleaseRuleSettings,
            cancellationToken: cancellationToken
        );

        return await FixtureWriter.WriteAsync(
            folder: this.TempFolder,
            fileName: Fixtures.RuleSetFileName,
            content: Fixtures.RuleSet,
            cancellationToken: cancellationToken
        );
    }

    private async ValueTask<string> ReadRuleActionDuringBuildAsync(CancellationToken cancellationToken)
    {
        string snapshot = await File.ReadAllTextAsync(
            Path.Combine(path1: this.TempFolder, path2: Fixtures.RuleSetSnapshotFileName),
            cancellationToken: cancellationToken
        );

        XElement rule = XDocument
            .Parse(snapshot)
            .Descendants("Rules")
            .Where(rules =>
                StringComparer.Ordinal.Equals(x: (string?)rules.Attribute("AnalyzerId"), y: Fixtures.RuleSetAnalyzerId)
            )
            .Descendants("Rule")
            .Single(candidate =>
                StringComparer.Ordinal.Equals(x: (string?)candidate.Attribute("Id"), y: Fixtures.RuleSetRuleId)
            );

        return (string?)rule.Attribute("Action") ?? string.Empty;
    }
}
