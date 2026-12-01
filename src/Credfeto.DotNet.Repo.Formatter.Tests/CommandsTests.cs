using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Credfeto.DotNet.Repo.Formatter.Constants;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.CleanUp;
using Credfeto.DotNet.Repo.Tools.Extensions;
using FunFair.Test.Common;
using NSubstitute;
using Xunit;

namespace Credfeto.DotNet.Repo.Formatter.Tests;

public sealed partial class CommandsTests : LoggingFolderCleanupTestBase
{
    private readonly Commands _commands;
    private readonly IDotNetBuild _dotNetBuild;
    private readonly IDotNetFilesDetector _dotNetFilesDetector;
    private readonly IProjectXmlRewriter _projectXmlRewriter;
    private readonly IResharperSuppressionToSuppressMessage _resharperSuppressionToSuppressMessage;
    private readonly ISourceFileReformatter _sourceFileReformatter;
    private readonly ISourceFileSuppressionRemover _sourceFileSuppressionRemover;
    private readonly IXmlDocCommentRemover _xmlDocCommentRemover;

    public CommandsTests(ITestOutputHelper output)
        : base(output)
    {
        this._projectXmlRewriter = GetSubstitute<IProjectXmlRewriter>();
        this._sourceFileReformatter = GetSubstitute<ISourceFileReformatter>();
        this._xmlDocCommentRemover = GetSubstitute<IXmlDocCommentRemover>();
        this._resharperSuppressionToSuppressMessage = GetSubstitute<IResharperSuppressionToSuppressMessage>();
        this._sourceFileSuppressionRemover = GetSubstitute<ISourceFileSuppressionRemover>();
        this._dotNetBuild = GetSubstitute<IDotNetBuild>();
        this._dotNetFilesDetector = GetSubstitute<IDotNetFilesDetector>();

        this.SetupPassThroughCsCleaners();

        this._commands = new Commands(
            projectXmlRewriter: this._projectXmlRewriter,
            sourceFileReformatter: this._sourceFileReformatter,
            xmlDocCommentRemover: this._xmlDocCommentRemover,
            resharperSuppressionToSuppressMessage: this._resharperSuppressionToSuppressMessage,
            sourceFileSuppressionRemover: this._sourceFileSuppressionRemover,
            dotNetBuild: this._dotNetBuild,
            dotNetFilesDetector: this._dotNetFilesDetector,
            logger: this.GetTypedLogger<Commands>()
        );
    }

    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    private void SetupPassThroughCsCleaners()
    {
        this._resharperSuppressionToSuppressMessage.Replace(Arg.Any<string>()).Returns(x => x.ArgAt<string>(0));
        this._xmlDocCommentRemover.RemoveXmlDocComments(Arg.Any<string>()).Returns(x => x.ArgAt<string>(0));
        this._sourceFileReformatter.ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(x => ValueTask.FromResult(x.ArgAt<string>(1)));
        this._sourceFileSuppressionRemover.RemoveSuppressionsAsync(
                Arg.Any<string>(),
                Arg.Any<string>(),
                Arg.Any<BuildContext>(),
                Arg.Any<CancellationToken>()
            )
            .Returns(x => ValueTask.FromResult(x.ArgAt<string>(1)));
    }

    private void SetupBuildRoot(string buildRoot, IReadOnlyList<string> projects)
    {
        this._dotNetFilesDetector.FindAsync(baseFolder: buildRoot, cancellationToken: Arg.Any<CancellationToken>())
            .Returns(new DotNetFiles(SourceDirectory: buildRoot, Solutions: [], Projects: projects));
        this._dotNetBuild.LoadBuildSettingsAsync(
                projects: Arg.Any<IReadOnlyList<string>>(),
                cancellationToken: Arg.Any<CancellationToken>()
            )
            .Returns(new BuildSettings(PublishableProjects: [], PackableProjects: [], Framework: null));
    }

    private async Task<string> CreateFileAsync(string relativePath, string content)
    {
        string fullPath = Path.Combine(path1: this.TempFolder, path2: relativePath);
        string? directory = Path.GetDirectoryName(fullPath);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(path: fullPath, contents: content, cancellationToken: this.CancellationToken());

        return fullPath;
    }

    private Task<string> ReadFileAsync(string path)
    {
        return File.ReadAllTextAsync(path: path, cancellationToken: this.CancellationToken());
    }

    private ValueTask<string> ReceivedRemoveSuppressionsAsync(int times)
    {
        return this
            ._sourceFileSuppressionRemover.ReceivedWithAnyArgs(times)
            .RemoveSuppressionsAsync(string.Empty, string.Empty, default, default);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public async Task CleanupAsyncReturnsErrorWhenRemoveSuppressionsWithoutBuildRootAsync(string? buildRoot)
    {
        int result = await this._commands.CleanupAsync(
            inputs: ["file.cs"],
            removeSuppressions: true,
            buildRoot: buildRoot,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
        await this._dotNetFilesDetector.DidNotReceive().FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncReturnsErrorWhenBuildRootDoesNotExistAsync()
    {
        string missingBuildRoot = Path.Combine(path1: this.TempFolder, path2: "does-not-exist");

        int result = await this._commands.CleanupAsync(
            inputs: ["file.cs"],
            removeSuppressions: false,
            buildRoot: missingBuildRoot,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
        await this._dotNetFilesDetector.DidNotReceive().FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncReturnsErrorWhenNoInputFilesAsync()
    {
        int result = await this._commands.CleanupAsync(
            inputs: [],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
    }

    [Fact]
    public async Task CleanupAsyncReturnsErrorWhenGlobMatchesNoFilesAsync()
    {
        string glob = Path.Combine(path1: this.TempFolder, path2: "*.doesnotexist");

        int result = await this._commands.CleanupAsync(
            inputs: [glob],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
    }

    [Fact]
    public async Task CleanupAsyncReturnsErrorForUnsupportedFileTypeAsync()
    {
        string file = await this.CreateFileAsync(relativePath: "readme.txt", content: "hello");

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
        await this
            ._sourceFileReformatter.DidNotReceive()
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncPropagatesCancellationTokenToReformatterAsync()
    {
        using CancellationTokenSource cancellationTokenSource = new();
        CancellationToken cancellationToken = cancellationTokenSource.Token;
        string file = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: cancellationToken
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), cancellationToken);
    }

    [Fact]
    public async Task CleanupAsyncPropagatesCancellationBeforeProcessingFilesWhenCancellationTokenAlreadyCancelledAsync()
    {
        using CancellationTokenSource cancellationTokenSource = new();
        await cancellationTokenSource.CancelAsync();
        CancellationToken cancellationToken = cancellationTokenSource.Token;
        string buildRoot = this.TempFolder;
        string csFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        this._dotNetFilesDetector.FindAsync(baseFolder: buildRoot, cancellationToken: cancellationToken)
            .Returns<DotNetFiles>(_ => throw new OperationCanceledException(cancellationToken));

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            this._commands.CleanupAsync(
                inputs: [csFile],
                removeSuppressions: true,
                buildRoot: buildRoot,
                cancellationToken: cancellationToken
            )
        );

        await this
            ._dotNetBuild.DidNotReceiveWithAnyArgs()
            .LoadBuildSettingsAsync(Arg.Any<IReadOnlyList<string>>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesExplicitCSharpFileAsync()
    {
        string file = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: "public class Foo { }", actual: await this.ReadFileAsync(file));
    }

    [Fact]
    [SuppressMessage(
        category: "Microsoft.Reliability",
        checkId: "CA2012: Use ValueTasks correctly",
        Justification = "NSubstitute mock setup requires calling async methods without awaiting"
    )]
    public async Task CleanupAsyncReturnsErrorExitCodeInsteadOfThrowingWhenReformatterFailsAsync()
    {
        string file = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        this._sourceFileReformatter.ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(_ =>
                ValueTask.FromException<string>(new InvalidOperationException("Simulated unexpected failure"))
            );

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
    }

    [Fact]
    public async Task CleanupAsyncWritesUpdatedCSharpFileContentAsync()
    {
        string file = await this.CreateFileAsync(
            relativePath: "Foo.cs",
            content: "// resharper disable\npublic class Foo { }"
        );
        this._resharperSuppressionToSuppressMessage.Replace(Arg.Any<string>()).Returns("public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: "public class Foo { }", actual: await this.ReadFileAsync(file));
    }

    [Fact]
    public async Task CleanupAsyncWritesCSharpFileContentWithXmlDocCommentsRemovedAsync()
    {
        string file = await this.CreateFileAsync(
            relativePath: "Foo.cs",
            content: "/// <summary>Foo</summary>\npublic class Foo { }"
        );
        this._xmlDocCommentRemover.RemoveXmlDocComments(Arg.Any<string>()).Returns("public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: "public class Foo { }", actual: await this.ReadFileAsync(file));
    }

    [Fact]
    public async Task CleanupAsyncDoesNotWriteFileWhenResultWouldBecomeUnparseableAsync()
    {
        const string original = "public class Foo { }";
        string file = await this.CreateFileAsync(relativePath: "Foo.cs", content: original);
        this._resharperSuppressionToSuppressMessage.Replace(Arg.Any<string>()).Returns("public class Foo {");

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: original, actual: await this.ReadFileAsync(file));
    }

    [Fact]
    public async Task CleanupAsyncDeduplicatesRepeatedInputsAsync()
    {
        string file = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [file, file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesFilesWhoseNamesDifferOnlyByCaseOnCaseSensitiveFileSystemsAsync()
    {
        Assert.SkipWhen(
            OperatingSystem.IsWindows() || OperatingSystem.IsMacOS(),
            reason: "Requires a case-sensitive file system"
        );

        string upper = await this.CreateFileAsync(relativePath: "Helper.cs", content: "public class Helper { }");
        string lower = await this.CreateFileAsync(relativePath: "helper.cs", content: "public class helper { }");

        int result = await this._commands.CleanupAsync(
            inputs: [upper, lower],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(upper, Arg.Any<string>(), Arg.Any<CancellationToken>());
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(lower, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesDirectoryInputRecursivelyExcludingGeneratedFilesAsync()
    {
        await this.CreateFileAsync(relativePath: Path.Combine("src", "Foo.cs"), content: "public class Foo { }");
        await this.CreateFileAsync(
            relativePath: Path.Combine("obj", "Debug", "Foo.cs"),
            content: "public class Foo2 { }"
        );
        await this.CreateFileAsync(
            relativePath: Path.Combine("bin", "Debug", "Foo.cs"),
            content: "public class Foo3 { }"
        );
        await this.CreateFileAsync(
            relativePath: Path.Combine("src", "bin", "Release", "Foo.cs"),
            content: "public class Foo4 { }"
        );
        await this.CreateFileAsync(
            relativePath: Path.Combine(".git", "objects", "Foo.cs"),
            content: "public class Foo5 { }"
        );
        await this.CreateFileAsync(relativePath: Path.Combine("generated", "Bar.cs"), content: "public class Bar { }");
        await this.CreateFileAsync(relativePath: "Baz.generated.cs", content: "public class Baz { }");
        await this.CreateFileAsync(relativePath: "readme.txt", content: "hello");

        int result = await this._commands.CleanupAsync(
            inputs: [this.TempFolder],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesDirectoryInputWhoseParentIsNamedBinAsync()
    {
        string file = await this.CreateFileAsync(
            relativePath: Path.Combine("bin", "repo", "src", "Foo.cs"),
            content: "public class Foo { }"
        );
        string directory = Path.Combine(this.TempFolder, "bin", "repo");

        int result = await this._commands.CleanupAsync(
            inputs: [directory],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(file, Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesProjectFilesInDirectoryInputAsync()
    {
        const string projectXml = "<Project Sdk=\"Microsoft.NET.Sdk\"></Project>";
        await this.CreateFileAsync(relativePath: Path.Combine("src", "Test.csproj"), content: projectXml);
        await this.CreateFileAsync(relativePath: Path.Combine("obj", "Test.csproj"), content: projectXml);

        int result = await this._commands.CleanupAsync(
            inputs: [this.TempFolder],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        this._projectXmlRewriter.Received(1).ReOrderIncludes(Arg.Any<XmlDocument>(), Arg.Any<string>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesGlobInputAsync()
    {
        await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        await this.CreateFileAsync(relativePath: "readme.txt", content: "hello");
        string glob = Path.Combine(path1: this.TempFolder, path2: "*.cs");

        int result = await this._commands.CleanupAsync(
            inputs: [glob],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncProcessesUnchangedProjectFileAsync()
    {
        const string projectXml = "<Project Sdk=\"Microsoft.NET.Sdk\"></Project>";
        string file = await this.CreateFileAsync(relativePath: "Test.csproj", content: projectXml);

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: projectXml, actual: await this.ReadFileAsync(file));
    }

    [Fact]
    public async Task CleanupAsyncRewritesProjectFileWhenPropertyGroupsReorderedAsync()
    {
        const string projectXml =
            "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net10.0</TargetFramework></PropertyGroup></Project>";
        string file = await this.CreateFileAsync(relativePath: "Test.csproj", content: projectXml);
        this._projectXmlRewriter.ReOrderPropertyGroups(Arg.Any<XmlDocument>(), Arg.Any<string>()).Returns(true);

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.NotEqual(expected: projectXml, actual: await this.ReadFileAsync(file), comparer: StringComparer.Ordinal);
    }

    [Fact]
    public async Task CleanupAsyncRewritesProjectFileWhenIncludesReorderedAsync()
    {
        const string projectXml =
            "<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><Compile Include=\"b.cs\" /><Compile Include=\"a.cs\" /></ItemGroup></Project>";
        string file = await this.CreateFileAsync(relativePath: "Test.csproj", content: projectXml);
        this._projectXmlRewriter.ReOrderIncludes(Arg.Any<XmlDocument>(), Arg.Any<string>()).Returns(true);

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.NotEqual(expected: projectXml, actual: await this.ReadFileAsync(file), comparer: StringComparer.Ordinal);
    }

    [Fact]
    public async Task CleanupAsyncRewritesProjectFileWhenReferenceMetadataNormalisedAsync()
    {
        const string projectXml =
            "<Project Sdk=\"Microsoft.NET.Sdk\"><ItemGroup><PackageReference Include=\"Alpha\"><Version>1.0.0</Version></PackageReference></ItemGroup></Project>";
        string file = await this.CreateFileAsync(relativePath: "Test.csproj", content: projectXml);
        this._projectXmlRewriter.NormaliseReferenceMetadata(Arg.Any<XmlDocument>(), Arg.Any<string>()).Returns(true);

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.NotEqual(expected: projectXml, actual: await this.ReadFileAsync(file), comparer: StringComparer.Ordinal);
        Received.InOrder(() =>
        {
            this._projectXmlRewriter.NormaliseReferenceMetadata(Arg.Any<XmlDocument>(), file);
            this._projectXmlRewriter.ReOrderPropertyGroups(Arg.Any<XmlDocument>(), file);
            this._projectXmlRewriter.ReOrderIncludes(Arg.Any<XmlDocument>(), file);
        });
    }

    [Fact]
    public async Task CleanupAsyncConvertsReferenceMetadataChildElementsToAttributesAsync()
    {
        const string projectXml =
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <ItemGroup>\n    <PackageReference Include=\"Alpha\">\n      <Version>1.0.0</Version>\n    </PackageReference>\n  </ItemGroup>\n</Project>\n";
        const string expectedXml =
            "<Project Sdk=\"Microsoft.NET.Sdk\">\n  <ItemGroup>\n    <PackageReference Include=\"Alpha\" Version=\"1.0.0\" />\n  </ItemGroup>\n</Project>\n";
        string file = await this.CreateFileAsync(relativePath: "Test.csproj", content: projectXml);

        int result = await this.CreateCommandsWithRealCleaners()
            .CleanupAsync(
                inputs: [file],
                removeSuppressions: false,
                buildRoot: null,
                cancellationToken: this.CancellationToken()
            );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: expectedXml, actual: await this.ReadFileAsync(file));
    }

    [Fact]
    public async Task CleanupAsyncDoesNotRewriteProjectFileWhenAlreadyCanonicalAsync()
    {
        const string rawXml = "<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup></PropertyGroup></Project>";
        XmlDocument document = new();
        document.LoadXml(rawXml);
        string canonicalXml = await ProjectXmlSerializer.ToProjectFileTextAsync(
            document: document,
            cancellationToken: this.CancellationToken()
        );
        string file = await this.CreateFileAsync(relativePath: "Test.csproj", content: canonicalXml);
        this._projectXmlRewriter.ReOrderPropertyGroups(Arg.Any<XmlDocument>(), Arg.Any<string>()).Returns(true);

        int result = await this._commands.CleanupAsync(
            inputs: [file],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        Assert.Equal(expected: canonicalXml, actual: await this.ReadFileAsync(file));
    }

    [Fact]
    public async Task CleanupAsyncRemovesSuppressionsWhenBuildRootConfiguredAsync()
    {
        string buildRoot = this.TempFolder;
        string project = await this.CreateFileAsync(
            relativePath: "Test.csproj",
            content: "<Project Sdk=\"Microsoft.NET.Sdk\" />"
        );
        string csFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        this.SetupBuildRoot(buildRoot: buildRoot, projects: [project]);

        int result = await this._commands.CleanupAsync(
            inputs: [csFile],
            removeSuppressions: true,
            buildRoot: buildRoot,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this.ReceivedRemoveSuppressionsAsync(1);
        await this
            ._dotNetFilesDetector.Received(1)
            .FindAsync(baseFolder: buildRoot, cancellationToken: Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncDoesNotRemoveSuppressionsWithoutBuildRootAsync()
    {
        string csFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [csFile],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this.ReceivedRemoveSuppressionsAsync(0);
    }

    [Fact]
    public async Task CleanupAsyncProcessesProjectFileWithoutUsingBuildContextForSuppressionsAsync()
    {
        string buildRoot = this.TempFolder;
        string project = await this.CreateFileAsync(
            relativePath: "Test.csproj",
            content: "<Project Sdk=\"Microsoft.NET.Sdk\" />"
        );
        this.SetupBuildRoot(buildRoot: buildRoot, projects: [project]);
        this._projectXmlRewriter.ReOrderPropertyGroups(Arg.Any<XmlDocument>(), Arg.Any<string>()).Returns(true);

        int result = await this._commands.CleanupAsync(
            inputs: [project],
            removeSuppressions: true,
            buildRoot: buildRoot,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this.ReceivedRemoveSuppressionsAsync(0);
    }

    [Fact]
    public async Task CleanupAsyncAllowsBuildRootWhenRemoveSuppressionsDisabledAsync()
    {
        string buildRoot = this.TempFolder;
        string csFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [csFile],
            removeSuppressions: false,
            buildRoot: buildRoot,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Success, actual: result);
        await this._dotNetFilesDetector.DidNotReceive().FindAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncContinuesBatchWhenOneFileFailsToProcessAsync()
    {
        const string projectXml = "<Project Sdk=\"Microsoft.NET.Sdk\"></Project>";
        string badProject = await this.CreateFileAsync(relativePath: "Bad.csproj", content: projectXml);
        string goodFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        this._projectXmlRewriter.ReOrderPropertyGroups(Arg.Any<XmlDocument>(), badProject)
            .Returns(_ => throw new XmlException("Duplicate property"));

        int result = await this._commands.CleanupAsync(
            inputs: [badProject, goodFile],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
        await this
            ._sourceFileReformatter.Received(1)
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CleanupAsyncReturnsErrorWithoutProcessingAnyFileWhenExplicitInputIsMissingAsync()
    {
        string missingFile = Path.Combine(path1: this.TempFolder, path2: "does-not-exist.cs");
        string goodFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        int result = await this._commands.CleanupAsync(
            inputs: [missingFile, goodFile],
            removeSuppressions: false,
            buildRoot: null,
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ExitCodes.Error, actual: result);
        await this
            ._sourceFileReformatter.DidNotReceive()
            .ReformatAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExpandGlobMatchesBareWildcardPatternAgainstProvidedCurrentDirectoryAsync()
    {
        string file = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        await this.CreateFileAsync(relativePath: "readme.txt", content: "hello");

        string[] results = [.. Commands.ExpandGlob(glob: "Foo*.cs", currentDirectory: this.TempFolder)];

        string result = Assert.Single(results);
        Assert.Equal(expected: file, actual: result);
    }

    [Fact]
    public async Task ExpandGlobMatchesDirectoryPrefixedGlobOnlyInThatSubdirectoryAsync()
    {
        string matchingFile = await this.CreateFileAsync(
            relativePath: Path.Combine("sub", "Foo.cs"),
            content: "public class Foo { }"
        );
        await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo2 { }");
        string glob = Path.Combine(path1: this.TempFolder, path2: "sub", path3: "Foo*.cs");

        string[] results = [.. Commands.ExpandGlob(glob: glob, currentDirectory: this.TempFolder)];

        string result = Assert.Single(results);
        Assert.Equal(expected: matchingFile, actual: result);
    }

    [Fact]
    public async Task ExpandGlobMatchesRelativeDirectoryPrefixedGlobAgainstProvidedCurrentDirectoryAsync()
    {
        string matchingFile = await this.CreateFileAsync(
            relativePath: Path.Combine("sub", "Foo.cs"),
            content: "public class Foo { }"
        );
        await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo2 { }");
        string glob = Path.Combine("sub", "Foo*.cs");

        string[] results = [.. Commands.ExpandGlob(glob: glob, currentDirectory: this.TempFolder)];

        string result = Assert.Single(results);
        Assert.Equal(expected: matchingFile, actual: result);
    }

    [Fact]
    public async Task ExpandGlobRecursesForBareDoubleWildcardPatternAgainstProvidedCurrentDirectoryAsync()
    {
        string rootFile = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        string nestedFile = await this.CreateFileAsync(
            relativePath: Path.Combine("sub", "Bar.cs"),
            content: "public class Bar { }"
        );

        string[] results =
        [
            .. Commands.ExpandGlob(glob: "**/*.cs", currentDirectory: this.TempFolder).Order(StringComparer.Ordinal),
        ];

        Assert.Equal(
            expected: new[] { rootFile, nestedFile }.Order(StringComparer.Ordinal),
            actual: results,
            comparer: StringComparer.Ordinal
        );
    }

    [Fact]
    public async Task ExpandGlobReturnsNoResultsWhenBareWildcardPatternMatchesNothingAsync()
    {
        await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");

        string[] results = [.. Commands.ExpandGlob(glob: "*.doesnotexist", currentDirectory: this.TempFolder)];

        Assert.Empty(results);
    }

    [Fact]
    public async Task ExpandGlobExcludesGeneratedFilesAsync()
    {
        string normal = await this.CreateFileAsync(relativePath: "Foo.cs", content: "public class Foo { }");
        await this.CreateFileAsync(
            relativePath: Path.Combine("obj", "Debug", "Attr.cs"),
            content: "public class Attr { }"
        );
        await this.CreateFileAsync(relativePath: Path.Combine("generated", "Gen.cs"), content: "public class Gen { }");
        await this.CreateFileAsync(relativePath: "Thing.generated.cs", content: "public class Thing { }");

        string[] results = [.. Commands.ExpandGlob(glob: "**/*.cs", currentDirectory: this.TempFolder)];

        string result = Assert.Single(results);
        Assert.Equal(expected: normal, actual: result);
    }
}
