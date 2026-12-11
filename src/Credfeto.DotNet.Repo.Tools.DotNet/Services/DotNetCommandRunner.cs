using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Extensions;

namespace Credfeto.DotNet.Repo.Tools.DotNet.Services;

public sealed class DotNetCommandRunner : IDotNetCommandRunner
{
    public ValueTask<(string[] Output, int ExitCode)> RunAsync(string arguments, CancellationToken cancellationToken)
    {
        ProcessStartInfo psi = new()
        {
            FileName = ExecutableResolver.Resolve(executable: "dotnet", overrideVariable: "DOTNET_HOST_PATH"),
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            Environment =
            {
                ["DOTNET_NOLOGO"] = "true",
                ["DOTNET_PRINT_TELEMETRY_MESSAGE"] = "0",
                ["DOTNET_ReadyToRun"] = "0",
                ["DOTNET_TC_QuickJitForLoops"] = "1",
                ["DOTNET_TieredPGO"] = "1",
                ["MSBUILDTERMINALLOGGER"] = "false",
            },
        };

        return ProcessRunner.ExecAsync(
            psi: psi,
            failedToStartMessage: "Failed to start dotnet",
            cancellationToken: cancellationToken
        );
    }
}
