using System.Threading.Tasks;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using Credfeto.DotNet.Repo.Tools.CleanUp.Benchmark.Tests.Bench;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.CleanUp.Benchmark.Tests;

public sealed class ProjectXmlRewriterBenchmarkTests : LoggingTestBase
{
    public ProjectXmlRewriterBenchmarkTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task Run_BenchmarksAsync()
    {
        (Summary _, AccumulationLogger logger) = await BenchmarkAsync<ProjectXmlRewriterBench>(
            this.CancellationToken()
        );

        this.Output.WriteLine(logger.GetLog());
    }
}
