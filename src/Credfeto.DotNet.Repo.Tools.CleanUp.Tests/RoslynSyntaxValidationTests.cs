using System;
using System.Linq;
using FunFair.Test.Common;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.CleanUp.Tests;

public sealed class RoslynSyntaxValidationTests : TestBase
{
    private const string ATTRIBUTE_NOT_VALID_IN_CONTEXT = "CS7014";

    // Without a core library the compiler cannot bind lambda bodies, so it would report nothing inside them.
    private static readonly MetadataReference CoreLibrary = MetadataReference.CreateFromFile(
        typeof(object).Assembly.Location
    );

    [Theory]
    [InlineData("class C { void M() { [A] int x = 5; } }")]
    [InlineData("class C { void M() { [A] const int x = 5; } }")]
    [InlineData("class C { void M() { [A] M(); } }")]
    [InlineData("class C { void M() { [A] return; } }")]
    [InlineData("class C { void M() { [A] if (true) { } } }")]
    [InlineData("class C { void M() { if (true) [A] return; } }")]
    [InlineData("class C { void M() { [A] { } } }")]
    [InlineData("class C { void M() { [A] foreach (var i in new int[0]) { } } }")]
    [InlineData("class C { void M() { [A] try { } finally { } } }")]
    [InlineData("class C { void M() { [A] label: return; } }")]
    [InlineData("class C { void M() { [A] ; } }")]
    [InlineData("class C { void M(int i) { switch (i) { case 1: [A] return; } } }")]
    [InlineData("class C { void M() { [A] int x = 5; [A] return; } }")]
    [InlineData("class C { int P { get { [A] return 1; } } }")]
    [InlineData("class C { void M() { System.Action a = () => { [A] return; }; } }")]
    [InlineData("class C { void M() { void L() { [A] return; } } }")]
    [InlineData("class C { void M() { System.Action<int> a = delegate([A] int i) { }; } }")]
    [InlineData("[A] int x = 5;")]
    [InlineData("class C { void M() { [A] [A] int x = 5; } }")]
    [InlineData("class C { void M() { System.Action<int> a = delegate([A] [A] int i) { }; } }")]
    [InlineData("class C { void M() { System.Action<int, int> a = delegate([A] int i, [A] int j) { }; } }")]
    public void CountErrorsShouldRejectAttributesTheCompilerRejects(string content)
    {
        Assert.True(this.CompilerRejectsAttributes(content), userMessage: "The compiler should reject the attribute");
        Assert.True(this.HasMisplacedAttributes(content), userMessage: "The attribute should be misplaced");
    }

    [Theory]
    [InlineData("class C { [return: A] int M() { return 1; } [method: A] void N() { } }")]
    [InlineData("class C { void M() { [return: A] int L() { return 1; } } }")]
    [InlineData("class C { void M() { [A] void L() { } } }")]
    [InlineData("class C { void M() { void L([A] int i) { } } }")]
    [InlineData("class C { void M() { System.Action a = [A] () => { }; } }")]
    [InlineData("class C { void M() { System.Action<int> a = ([A] int i) => { }; } }")]
    [InlineData("[A] class C { [A] int f; [A] int P { [A] get; [A] set; } [A] void M([A] int i) { } }")]
    [InlineData("[A] enum E { [A] One }")]
    [InlineData("[A] record R([A] int I);")]
    [InlineData("class C<[A] T> { [A] C() { } }")]
    [InlineData("class C { void M() { int x = 5; return; } }")]
    [InlineData("class C { void M() {\n#if NEVER\n[A] int x = 5;\n#endif\n} }")]
    [InlineData("class C { void M() { System.Action a = delegate { [A] void L() { } }; } }")]
    public void CountErrorsShouldAllowAttributesTheCompilerAllows(string content)
    {
        Assert.False(this.CompilerRejectsAttributes(content), userMessage: "The compiler should allow the attribute");
        Assert.False(this.HasMisplacedAttributes(content), userMessage: "The attribute should not be misplaced");
    }

    [Theory]
    [InlineData("class C { void M(int i) { switch (i) { [A] case 1: return; } } }")]
    [InlineData("class C { int[] f = [ [A] 1 ]; }")]
    [InlineData("class C { void M( { } }")]
    public void CountErrorsShouldReportSyntaxErrors(string content)
    {
        (int syntaxErrors, _) = RoslynSyntaxValidation.CountErrors(
            content: content,
            cancellationToken: this.CancellationToken()
        );

        Assert.NotEqual(expected: 0, actual: syntaxErrors);
    }

    private bool HasMisplacedAttributes(string content)
    {
        (int syntaxErrors, int misplacedAttributes) = RoslynSyntaxValidation.CountErrors(
            content: content,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: 0, actual: syntaxErrors);

        return misplacedAttributes != 0;
    }

    private bool CompilerRejectsAttributes(string content)
    {
        SyntaxTree tree = CSharpSyntaxTree.ParseText(text: content, cancellationToken: this.CancellationToken());

        return CSharpCompilation
            .Create(assemblyName: "Example")
            .AddReferences(CoreLibrary)
            .AddSyntaxTrees(tree)
            .GetDiagnostics(cancellationToken: this.CancellationToken())
            .Any(d => StringComparer.Ordinal.Equals(x: d.Id, y: ATTRIBUTE_NOT_VALID_IN_CONTEXT));
    }
}
