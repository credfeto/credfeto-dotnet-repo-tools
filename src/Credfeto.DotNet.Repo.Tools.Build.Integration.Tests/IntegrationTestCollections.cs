namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests;

internal static class IntegrationTestCollections
{
    // Tests that drive the dotnet SDK share the machine-wide build server, so they must not run in parallel.
    public const string DotNetSdk = "DotNet SDK";
}
