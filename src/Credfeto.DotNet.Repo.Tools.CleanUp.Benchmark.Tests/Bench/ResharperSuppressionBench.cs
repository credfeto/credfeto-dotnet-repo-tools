using System.Diagnostics.CodeAnalysis;
using BenchmarkDotNet.Attributes;
using Credfeto.DotNet.Repo.Tools.CleanUp.Services;

namespace Credfeto.DotNet.Repo.Tools.CleanUp.Benchmark.Tests.Bench;

// In-process: BenchmarkDotNet 0.15.8's out-of-process toolchain cannot validate the SDK for net11.0
[InProcess]
// Smoke configuration: a short run catches regressions without a multi-minute default BenchmarkDotNet run
[WarmupCount(1)]
[IterationCount(3)]
[MemoryDiagnoser(false)]
[SuppressMessage(
    category: "FunFair.CodeAnalysis",
    checkId: "FFS0012: Make sealed static or abstract",
    Justification = "Benchmark"
)]
public class ResharperSuppressionBench
{
    private readonly ResharperSuppressionToSuppressMessage _service = new();

    private const string SAMPLE_CONTENT = """
        using System;
        using System.Collections.Generic;

        namespace Credfeto.DotNet.Repo.Tools.CleanUp.Benchmark.Tests.Example;

        [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "ClassNeverInstantiated.Global", Justification="TODO: Review")]
        public sealed class MyService
        {
            [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "UnusedMember.Global", Justification="TODO: Review")]
            public void DoNothing() { }

            [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "MemberCanBePrivate.Global", Justification="TODO: Review")]
            public string Name { get; set; } = string.Empty;

            [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "InconsistentNaming", Justification="TODO: Review")]
            private int _myField;

            [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "UnusedType.Local", Justification="TODO: Review")]
            private sealed class Inner { }

            [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "HeapView.BoxingAllocation", Justification="TODO: Review")]
            public object Box(int x) => x;

            [System.Diagnostics.CodeAnalysis.SuppressMessage("ReSharper", "RedundantDefaultMemberInitializer", Justification="TODO: Review")]
            private bool _flag = false;
        }
        """;

    [Benchmark]
    public string Replace()
    {
        return this._service.Replace(SAMPLE_CONTENT);
    }
}
