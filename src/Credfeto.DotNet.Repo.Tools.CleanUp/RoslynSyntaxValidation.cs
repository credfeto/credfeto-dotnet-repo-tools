using System.Linq;
using System.Threading;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace Credfeto.DotNet.Repo.Tools.CleanUp;

public static class RoslynSyntaxValidation
{
    public static int CountSyntaxErrors(string content, in CancellationToken cancellationToken)
    {
        return CountSyntaxErrors(
            tree: Parse(content: content, cancellationToken: cancellationToken),
            cancellationToken: cancellationToken
        );
    }

    // Two independent checks: the parser's own errors catch problems such as an attribute list before
    // a case label or a collection element; the second count catches attribute lists that parse fine
    // but are illegal where they now sit (e.g. before a local declaration or statement).
    public static (int SyntaxErrors, int MisplacedAttributes) CountErrors(
        string content,
        in CancellationToken cancellationToken
    )
    {
        SyntaxTree tree = Parse(content: content, cancellationToken: cancellationToken);

        return (
            CountSyntaxErrors(tree: tree, cancellationToken: cancellationToken),
            CountMisplacedAttributes(tree: tree, cancellationToken: cancellationToken)
        );
    }

    private static SyntaxTree Parse(string content, in CancellationToken cancellationToken)
    {
        return CSharpSyntaxTree.ParseText(text: content, cancellationToken: cancellationToken);
    }

    private static int CountSyntaxErrors(SyntaxTree tree, in CancellationToken cancellationToken)
    {
        return tree.GetDiagnostics(cancellationToken: cancellationToken)
            .Count(d => d.Severity == DiagnosticSeverity.Error);
    }

    // The compiler reports these as CS7014, but creating a CSharpCompilation to ask it would keep Roslyn's
    // binder in the native tools, which is large and not trim-safe (IL2091).
    private static int CountMisplacedAttributes(SyntaxTree tree, in CancellationToken cancellationToken)
    {
        return tree.GetCompilationUnitRoot(cancellationToken)
            .DescendantNodes()
            .OfType<AttributeListSyntax>()
            .Count(IsMisplaced);
    }

    private static bool IsMisplaced(AttributeListSyntax attributes)
    {
        return IsOnStatement(attributes) || IsOnDelegateParameter(attributes);
    }

    // Local functions are statements too, but they can have attributes.
    private static bool IsOnStatement(AttributeListSyntax attributes)
    {
        return attributes.Parent is StatementSyntax and not LocalFunctionStatementSyntax;
    }

    // delegate (int x) { ... }
    private static bool IsOnDelegateParameter(AttributeListSyntax attributes)
    {
        return attributes.Parent is ParameterSyntax parameter
            && parameter.Parent?.Parent is AnonymousMethodExpressionSyntax;
    }
}
