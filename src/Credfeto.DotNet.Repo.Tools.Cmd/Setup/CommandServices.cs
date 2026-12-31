using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Credfeto.DotNet.Repo.Tools.Cmd.Setup;

// The one container that both the commands and the self-test run in, so the self-test checks what the commands use.
internal static class CommandServices
{
    public static ServiceProvider Create(Action<IServiceCollection> configureServices)
    {
        ServiceCollection services = new();
        services.AddLogging(ConfigureLogging);
        configureServices(services);

        return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
    }

    public static Commands CreateCommands(IServiceProvider serviceProvider)
    {
        Logging.InitializeLogging(serviceProvider.GetRequiredService<ILoggerFactory>());

        return ActivatorUtilities.CreateInstance<Commands>(serviceProvider);
    }

    private static void ConfigureLogging(ILoggingBuilder logging)
    {
        logging
            .AddFilter(category: "Microsoft", level: LogLevel.Warning)
            .AddFilter(category: "System.Net.Http.HttpClient", level: LogLevel.Warning)
            .ClearProviders();
    }
}
