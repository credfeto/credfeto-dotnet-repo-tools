using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Help;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Cmd.Constants;
using Microsoft.Extensions.DependencyInjection;

namespace Credfeto.DotNet.Repo.Tools.Cmd.Setup;

public static class CommandLineRunner
{
    // How long a cancelled command has to stop before the process exits anyway.
    private static readonly TimeSpan TerminationTimeout = TimeSpan.FromSeconds(5);

    public static async Task<int> RunAsync(
        IReadOnlyList<string> args,
        Action<IServiceCollection> configureServices,
        TextWriter output,
        TextWriter error,
        CancellationToken cancellationToken
    )
    {
        // A value that starts with @ is an ordinary value, not a file of more arguments.
        ParserConfiguration parserConfiguration = new() { ResponseFileTokenReplacer = null };
        ParseResult parseResult = new CommandLineDefinition(configureServices)
            .CreateRootCommand()
            .Parse(args: args, configuration: parserConfiguration);

        // Exceptions must reach the caller so it can map them to exit codes.
        InvocationConfiguration configuration = new()
        {
            EnableDefaultExceptionHandler = false,
            ProcessTerminationTimeout = TerminationTimeout,
            Output = output,
            Error = error,
        };

        try
        {
            int exitCode = await parseResult.InvokeAsync(
                configuration: configuration,
                cancellationToken: cancellationToken
            );

            return parseResult.Action is HelpAction ? ExitCodes.HelpShown : exitCode;
        }
        catch (OperationCanceledException)
        {
            return ExitCodes.Cancelled;
        }
    }
}
