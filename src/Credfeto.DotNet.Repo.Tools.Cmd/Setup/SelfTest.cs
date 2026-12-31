using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Cmd.Constants;
using Microsoft.Extensions.DependencyInjection;

namespace Credfeto.DotNet.Repo.Tools.Cmd.Setup;

// Constructs the commands from the real container, so a published (trimmed or native AOT) binary can prove its
// services still resolve without running a real command.
internal static class SelfTest
{
    public static async Task<int> RunAsync(
        Action<IServiceCollection> configureServices,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken
    )
    {
        try
        {
            await using (ServiceProvider serviceProvider = CommandServices.Create(configureServices))
            {
                _ = CommandServices.CreateCommands(serviceProvider);
            }

            await output.WriteLineAsync("Self test passed".AsMemory(), cancellationToken: cancellationToken);

            return ExitCodes.Success;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            await error.WriteLineAsync(
                $"Self test failed: {exception.Message}".AsMemory(),
                cancellationToken: cancellationToken
            );

            return ExitCodes.Error;
        }
    }
}
