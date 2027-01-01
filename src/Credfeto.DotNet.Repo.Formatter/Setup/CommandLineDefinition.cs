using System;
using System.CommandLine;
using System.CommandLine.Help;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Credfeto.DotNet.Repo.Formatter.Setup;

internal sealed class CommandLineDefinition
{
    public const string ToolName = "cscleanup";

    private readonly Option<string> _buildRoot = new("--build-root")
    {
        Description = "Root directory used for dotnet build when --remove-suppressions is enabled",
    };

    private readonly Action<IServiceCollection> _configureServices;

    private readonly Argument<string[]> _inputs = new("inputs")
    {
        Description = "Files, globs, or folders to process (required unless --self-test is given)",
        Arity = ArgumentArity.ZeroOrMore,
    };

    private readonly Option<bool> _removeSuppressions = new("--remove-suppressions")
    {
        Description = "Remove redundant [SuppressMessage] attributes (requires --build-root)",
    };

    private readonly Option<bool> _selfTest = new("--self-test")
    {
        Description = "Check the tool can start, then exit without processing any files",
    };

    public CommandLineDefinition(Action<IServiceCollection> configureServices)
    {
        this._configureServices = configureServices;
    }

    public Command CreateRootCommand()
    {
        // RootCommand always takes its name from the executable file, and the help has to show the installed name.
        // Sort order: the order the help lists them in
        Command rootCommand = new(name: ToolName, description: "Format C# source files and project files")
        {
            this._removeSuppressions,
            this._buildRoot,
            this._selfTest,
            this._inputs,
            new HelpOption(),
            new VersionOption(),
        };

        rootCommand.SetAction(this.RunAsync);

        return rootCommand;
    }

    private async Task<int> RunAsync(ParseResult parsed, CancellationToken cancellationToken)
    {
        await using (ServiceProvider serviceProvider = this.CreateServiceProvider())
        {
            Logging.InitializeLogging(serviceProvider.GetRequiredService<ILoggerFactory>());

            if (parsed.GetValue(this._selfTest))
            {
                return StartupSelfTest.Run(
                    serviceProvider: serviceProvider,
                    errorOutput: parsed.InvocationConfiguration.Error
                );
            }

            Commands commands = ActivatorUtilities.CreateInstance<Commands>(serviceProvider);

            return await commands.CleanupAsync(
                inputs: parsed.GetValue(this._inputs) ?? [],
                removeSuppressions: parsed.GetValue(this._removeSuppressions),
                buildRoot: parsed.GetValue(this._buildRoot),
                cancellationToken: cancellationToken
            );
        }
    }

    private ServiceProvider CreateServiceProvider()
    {
        ServiceCollection services = new();
        services.AddLogging(ConfigureLogging);
        this._configureServices(services);

        return services.BuildServiceProvider();
    }

    private static void ConfigureLogging(ILoggingBuilder logging)
    {
        logging
            .AddFilter(category: "Microsoft", level: LogLevel.Warning)
            .AddFilter(category: "System.Net.Http.HttpClient", level: LogLevel.Warning)
            .ClearProviders();
    }
}
