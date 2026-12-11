using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Credfeto.DotNet.Repo.Tools.Build.Helpers;
using Credfeto.DotNet.Repo.Tools.Extensions;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Build.Tests.Helpers;

public sealed class DotNetProcessStartInfoTests : TestBase
{
    private const string WORKING_DIRECTORY = "/work dir/My Solution";

    // Sort order: Execution order (as passed to dotnet)
    private static readonly IReadOnlyList<string> Arguments =
    [
        "build",
        "/work dir/My Project/My Project.csproj",
        "--no-restore",
    ];

    [Fact]
    public static void CreateUsesResolvedDotNetExecutable()
    {
        ProcessStartInfo psi = DotNetProcessStartInfo.Create(workingDirectory: WORKING_DIRECTORY, arguments: Arguments);

        Assert.Equal(
            expected: ExecutableResolver.Resolve(executable: "dotnet", overrideVariable: "DOTNET_HOST_PATH"),
            actual: psi.FileName
        );
        Assert.True(
            Path.IsPathFullyQualified(psi.FileName),
            userMessage: $"Expected a fully qualified path to dotnet but got {psi.FileName}"
        );
    }

    [Fact]
    public static void CreateUsesWorkingDirectory()
    {
        ProcessStartInfo psi = DotNetProcessStartInfo.Create(workingDirectory: WORKING_DIRECTORY, arguments: Arguments);

        Assert.Equal(expected: WORKING_DIRECTORY, actual: psi.WorkingDirectory);
    }

    [Fact]
    public static void CreatePassesEachArgumentSeparatelyInOrder()
    {
        ProcessStartInfo psi = DotNetProcessStartInfo.Create(workingDirectory: WORKING_DIRECTORY, arguments: Arguments);

        Assert.Equal(expected: Arguments, actual: psi.ArgumentList);
        Assert.Equal(expected: string.Empty, actual: psi.Arguments);
    }

    [Fact]
    public static void CreateRedirectsOutputWithoutShell()
    {
        ProcessStartInfo psi = DotNetProcessStartInfo.Create(workingDirectory: WORKING_DIRECTORY, arguments: Arguments);

        Assert.True(psi.RedirectStandardOutput, userMessage: "Standard output should be redirected");
        Assert.True(psi.RedirectStandardError, userMessage: "Standard error should be redirected");
        Assert.False(psi.UseShellExecute, userMessage: "Shell execute should not be used");
        Assert.True(psi.CreateNoWindow, userMessage: "No window should be created");
    }

    [Theory]
    [InlineData("DOTNET_NOLOGO", "true")]
    [InlineData("DOTNET_PRINT_TELEMETRY_MESSAGE", "0")]
    [InlineData("DOTNET_ReadyToRun", "0")]
    [InlineData("DOTNET_TC_QuickJitForLoops", "1")]
    [InlineData("DOTNET_TieredPGO", "1")]
    [InlineData("MSBUILDTERMINALLOGGER", "false")]
    public static void CreateSetsBuildEnvironment(string name, string expected)
    {
        ProcessStartInfo psi = DotNetProcessStartInfo.Create(workingDirectory: WORKING_DIRECTORY, arguments: Arguments);

        Assert.Equal(expected: expected, actual: psi.Environment[name]);
    }
}
