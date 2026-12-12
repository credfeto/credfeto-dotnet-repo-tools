using System;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;

internal sealed class TestServiceProviderFactory : IServiceProviderFactory
{
    public IServiceProvider Build(IServiceCollection serviceCollection)
    {
        return serviceCollection.BuildServiceProvider();
    }
}
