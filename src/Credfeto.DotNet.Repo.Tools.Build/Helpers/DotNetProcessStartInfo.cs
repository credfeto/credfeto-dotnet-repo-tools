using System.Collections.Generic;
using System.Diagnostics;
using Credfeto.DotNet.Repo.Tools.Extensions;

namespace Credfeto.DotNet.Repo.Tools.Build.Helpers;

public static class DotNetProcessStartInfo
{
    public static ProcessStartInfo Create(string workingDirectory, IReadOnlyList<string> arguments)
    {
        ProcessStartInfo psi = new()
        {
            FileName = ExecutableResolver.Resolve(executable: "dotnet", overrideVariable: "DOTNET_HOST_PATH"),
            WorkingDirectory = workingDirectory,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            Environment =
            {
                // Sort order: Alphabetical by variable name (ordinal)
                ["DOTNET_NOLOGO"] = "true",
                ["DOTNET_PRINT_TELEMETRY_MESSAGE"] = "0",
                ["DOTNET_ReadyToRun"] = "0",
                ["DOTNET_TC_QuickJitForLoops"] = "1",
                ["DOTNET_TieredPGO"] = "1",
                ["MSBUILDTERMINALLOGGER"] = "false",
            },
        };

        foreach (string argument in arguments)
        {
            psi.ArgumentList.Add(argument);
        }

        return psi;
    }
}
