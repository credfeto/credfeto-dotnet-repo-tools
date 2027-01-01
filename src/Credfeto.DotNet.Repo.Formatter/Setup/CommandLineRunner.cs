using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Help;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Formatter.Constants;
using Microsoft.Extensions.DependencyInjection;

namespace Credfeto.DotNet.Repo.Formatter.Setup;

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
        ParseResult parseResult = Parse(args: args, configureServices: configureServices);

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

    private static ParseResult Parse(IReadOnlyList<string> args, Action<IServiceCollection> configureServices)
    {
        // An input that starts with @ is a file name, not a file of more arguments.
        ParserConfiguration configuration = new() { ResponseFileTokenReplacer = null };

        // The parser skips a first argument that matches the tool's own name, which would lose a folder of that name,
        // so the name is always passed ahead of the real arguments.
        return new CommandLineDefinition(configureServices)
            .CreateRootCommand()
            .Parse(args: [CommandLineDefinition.ToolName, .. args], configuration: configuration);
    }
}
