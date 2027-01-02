using System;
using System.Collections.Generic;
using System.CommandLine;
using System.CommandLine.Help;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Cmd.Constants;
using Microsoft.Extensions.DependencyInjection;

namespace Credfeto.DotNet.Repo.Tools.Cmd.Setup;

internal sealed class CommandLineDefinition
{
    private readonly Action<IServiceCollection> _configureServices;

    private readonly Option<string> _packages = RequiredOption(
        name: "--packages",
        alias: "-p",
        description: "Packages.json file to load"
    );

    private readonly Option<string> _release = RequiredOption(
        name: "--release",
        alias: "-l",
        description: "release.config file to load"
    );

    private readonly Option<string> _repositories = RequiredOption(
        name: "--repositories",
        alias: "-r",
        description: "repos.lst file containing list of repositories"
    );

    private readonly Option<string> _template = RequiredOption(
        name: "--template",
        alias: "-m",
        description: "Template repository to clone"
    );

    private readonly Option<string> _tracking = RequiredOption(
        name: "--tracking",
        alias: "-t",
        description: "folder where to write tracking.json file"
    );

    private readonly Option<string> _work = RequiredOption(
        name: "--work",
        alias: "-w",
        description: "folder where to clone repositories"
    );

    public CommandLineDefinition(Action<IServiceCollection> configureServices)
    {
        this._configureServices = configureServices;
    }

    public Command CreateRootCommand()
    {
        // RootCommand always takes its name from the executable file, and the help has to show the installed name.
        // Sort order: the order the help lists them in
        Command rootCommand = new(name: "updaterepo", description: "Dotnet Repository Update tools")
        {
            this.UpdatePackages(),
            this.UpdateTemplate(),
            this.CodeCleanup(),
            this.ReduceDependencies(),
            this.CheckDependencies(),
            this.SelfTestCommand(),
            new HelpOption(),
            new VersionOption(),
        };

        // Running the tool with no arguments shows the help.
        rootCommand.SetAction(static parsed => new HelpAction().Invoke(parsed));

        return rootCommand;
    }

    private Command UpdatePackages()
    {
        Option<string> cache = new("--cache", "-c") { Description = "package cache file" };
        Option<string[]> source = new("--source", "-s")
        {
            Description = "Urls to additional NuGet feeds to load (repeatable, or comma-separated)",
        };

        // Sort order: the order the help lists them in
        Command command = new(name: CommandNames.UpdatePackages, description: "Update all packages in all repositories")
        {
            this._repositories,
            this._template,
            cache,
            this._tracking,
            this._packages,
            this._work,
            this._release,
            source,
        };

        command.SetAction(
            (parsed, cancellationToken) =>
                this.RunAsync(commands =>
                    commands.UpdatePackagesAsync(
                        repositories: parsed.GetRequiredValue(this._repositories),
                        template: parsed.GetRequiredValue(this._template),
                        tracking: parsed.GetRequiredValue(this._tracking),
                        packages: parsed.GetRequiredValue(this._packages),
                        work: parsed.GetRequiredValue(this._work),
                        release: parsed.GetRequiredValue(this._release),
                        cache: parsed.GetValue(cache),
                        source: SplitOnCommas(parsed.GetValue(source) ?? []),
                        cancellationToken: cancellationToken
                    )
                )
        );

        return command;
    }

    private Command UpdateTemplate()
    {
        Option<string> templateConfig = RequiredOption(
            name: "--template-config",
            alias: "-c",
            description: "template.config file to load"
        );

        // Sort order: the order the help lists them in
        Command command = new(
            name: CommandNames.UpdateTemplate,
            description: "Update repos from template in all repositories"
        )
        {
            this._repositories,
            this._template,
            templateConfig,
            this._tracking,
            this._packages,
            this._work,
            this._release,
        };

        command.SetAction(
            (parsed, cancellationToken) =>
                this.RunAsync(commands =>
                    commands.UpdateFromTemplateAsync(
                        repositories: parsed.GetRequiredValue(this._repositories),
                        template: parsed.GetRequiredValue(this._template),
                        templateConfig: parsed.GetRequiredValue(templateConfig),
                        tracking: parsed.GetRequiredValue(this._tracking),
                        packages: parsed.GetRequiredValue(this._packages),
                        work: parsed.GetRequiredValue(this._work),
                        release: parsed.GetRequiredValue(this._release),
                        cancellationToken: cancellationToken
                    )
                )
        );

        return command;
    }

    private Command CodeCleanup()
    {
        Command command = this.BulkCommand(
            name: CommandNames.CodeCleanup,
            description: "Perform code cleanup in all repositories"
        );

        command.SetAction(
            (parsed, cancellationToken) =>
                this.RunAsync(commands =>
                    commands.CodeCleanupAsync(
                        repositories: parsed.GetRequiredValue(this._repositories),
                        template: parsed.GetRequiredValue(this._template),
                        tracking: parsed.GetRequiredValue(this._tracking),
                        work: parsed.GetRequiredValue(this._work),
                        cancellationToken: cancellationToken
                    )
                )
        );

        return command;
    }

    private Command ReduceDependencies()
    {
        Command command = this.BulkCommand(
            name: CommandNames.ReduceDependencies,
            description: "Reduce dependencies in all repositories"
        );

        command.SetAction(
            (parsed, cancellationToken) =>
                this.RunAsync(commands =>
                    commands.ReduceDependenciesAsync(
                        repositories: parsed.GetRequiredValue(this._repositories),
                        template: parsed.GetRequiredValue(this._template),
                        tracking: parsed.GetRequiredValue(this._tracking),
                        work: parsed.GetRequiredValue(this._work),
                        cancellationToken: cancellationToken
                    )
                )
        );

        return command;
    }

    // A command that takes only the options every bulk command shares.
    private Command BulkCommand(string name, string description)
    {
        // Sort order: the order the help lists them in
        return new(name: name, description: description)
        {
            this._repositories,
            this._template,
            this._tracking,
            this._work,
        };
    }

    private Command CheckDependencies()
    {
        Option<string> sourceFolder = RequiredOption(
            name: "--source-folder",
            alias: "-s",
            description: "folder where the dotnet source is"
        );

        Command command = new(name: CommandNames.CheckDependencies, description: "Reduce dependencies one folder")
        {
            sourceFolder,
        };

        command.SetAction(
            (parsed, cancellationToken) =>
                this.RunAsync(commands =>
                    commands.CheckDependenciesAsync(
                        sourceFolder: parsed.GetRequiredValue(sourceFolder),
                        cancellationToken: cancellationToken
                    )
                )
        );

        return command;
    }

    // A command rather than an option, so that it cannot be combined with a command that changes repositories.
    private Command SelfTestCommand()
    {
        Command command = new(
            name: CommandNames.SelfTest,
            description: "Check the application's services can be created"
        );

        command.SetAction(
            (parsed, cancellationToken) =>
                SelfTest.RunAsync(
                    configureServices: this._configureServices,
                    output: parsed.InvocationConfiguration.Output,
                    error: parsed.InvocationConfiguration.Error,
                    cancellationToken: cancellationToken
                )
        );

        return command;
    }

    private async Task<int> RunAsync(Func<Commands, Task<int>> command)
    {
        await using (ServiceProvider serviceProvider = CommandServices.Create(this._configureServices))
        {
            return await command(CommandServices.CreateCommands(serviceProvider));
        }
    }

    private static Option<string> RequiredOption(string name, string alias, string description)
    {
        return new(name, alias) { Description = description, Required = true };
    }

    private static IReadOnlyList<string> SplitOnCommas(IReadOnlyList<string> values)
    {
        return [.. values.SelectMany(value => value.Split(','))];
    }
}
