using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Formatter.Setup;
using Credfeto.DotNet.Repo.Tools.CleanUp;
using FunFair.Test.Common;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Credfeto.DotNet.Repo.Formatter.Tests;

// Runs the real command line (parsing, help and exit codes) with the real services.
public sealed class CommandLineTests : LoggingFolderCleanupTestBase
{
    private const int SUCCESS = 0;
    private const int ERROR = 1;
    private const int HELP_SHOWN = 129;
    private const int CANCELLED = 130;

    private const string UNFORMATTED_SOURCE = "public class Foo{public int Bar(){return 1;}}";

    private const string FORMATTED_SOURCE =
        "public class Foo\n{\n    public int Bar()\n    {\n        return 1;\n    }\n}\n";

    public CommandLineTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task FormatsEveryInputFileAsync()
    {
        string first = await this.CreateFileAsync("First.cs");
        string second = await this.CreateFileAsync("Second.cs");

        CommandLineResult result = await this.RunAsync([first, second]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(first);
        await this.AssertFormattedAsync(second);
    }

    [Fact]
    public async Task FormatsEveryInputFileWhenNamesContainCommasOrBracketsAsync()
    {
        string comma = await this.CreateFileAsync("First,Second.cs");
        string brackets = await this.CreateFileAsync("[Third].cs");

        CommandLineResult result = await this.RunAsync([comma, brackets]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(comma);
        await this.AssertFormattedAsync(brackets);
    }

    [Fact]
    public async Task CancellingWhileAFileIsBeingFormattedStopsTheCommandAndLeavesTheFileAloneAsync()
    {
        string file = await this.CreateFileAsync("Foo.cs");

        using CancellationTokenSource cancellationTokenSource = new();

        CommandLineResult result = await RunAsync(
            args: [file],
            configureServices: services =>
                services
                    .AddServices()
                    .AddSingleton<ISourceFileReformatter>(new CancellingReformatter(cancellationTokenSource)),
            cancellationToken: cancellationTokenSource.Token
        );

        Assert.Equal(expected: CANCELLED, actual: result.ExitCode);
        await this.AssertUnchangedAsync(file);
    }

    [Fact]
    public async Task FormatsAFolderWhenBuildRootIsGivenWithoutRemoveSuppressionsAsync()
    {
        string folder = Path.Combine(path1: this.TempFolder, path2: "Folder");
        string file = await this.CreateFileAsync("Folder/Foo.cs");

        CommandLineResult result = await this.RunAsync(["--build-root", this.TempFolder, folder]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(file);
    }

    [Fact]
    public async Task SelfTestSucceedsWithoutInputsAsync()
    {
        CommandLineResult result = await this.RunAsync(["--self-test"]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
    }

    [Fact]
    public async Task SelfTestIgnoresInputsAsync()
    {
        string file = await this.CreateFileAsync("Foo.cs");

        CommandLineResult result = await this.RunAsync(["--self-test", file]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertUnchangedAsync(file);
    }

    [Fact]
    public async Task SelfTestIgnoresUnknownOptionsAsync()
    {
        CommandLineResult result = await this.RunAsync(["--self-test", "--bogus"]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
    }

    [Fact]
    public async Task SelfTestReportsABrokenDependencyGraphAsync()
    {
        CommandLineResult result = await RunAsync(
            args: ["--self-test"],
            configureServices: static _ => { },
            cancellationToken: this.CancellationToken()
        );

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        Assert.StartsWith(
            expectedStartString: "Self-test failed: ",
            actualString: result.Error,
            comparisonType: StringComparison.Ordinal
        );
    }

    [Fact]
    public async Task InputsAfterEndOfOptionsAreFormattedAsync()
    {
        string file = await this.CreateFileAsync("Foo.cs");

        CommandLineResult result = await this.RunAsync(["--", file]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(file);
    }

    [Fact]
    public async Task InputsStartingWithADashAfterEndOfOptionsAreFormattedAsync()
    {
        string file = await this.CreateFileAsync("Foo.cs");

        CommandLineResult result = await this.RunAsync(["--", StartWithDash(file)]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(file);
    }

    [Fact]
    public async Task OptionValueStartingWithADashIsNotAnUnknownOptionAsync()
    {
        string file = await this.CreateFileAsync("Foo.cs");

        CommandLineResult result = await this.RunAsync(["--build-root", StartWithDash(this.TempFolder), file]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(file);
    }

    [Theory]
    [InlineData("--bogus")]
    [InlineData("-b")]
    [InlineData("--exclude=**/Migrations/*.cs")]
    public async Task UnknownOptionIsReportedAndLeavesTheFileAloneAsync(string option)
    {
        string file = await this.CreateFileAsync("Foo.cs");

        CommandLineResult result = await this.RunAsync([option, file, "--", file]);

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        Assert.StartsWith(
            expectedStartString: $"Unknown option: {option}",
            actualString: result.Error,
            comparisonType: StringComparison.Ordinal
        );
        await this.AssertUnchangedAsync(file);
    }

    [Fact]
    public async Task FirstInputNamedAfterTheToolIsFormattedAsync()
    {
        string folder = Path.Combine(path1: this.TempFolder, path2: "cscleanup");
        string file = await this.CreateFileAsync("cscleanup/Foo.cs");

        CommandLineResult result = await this.RunAsync([folder]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        await this.AssertFormattedAsync(file);
    }

    [Fact]
    public async Task InputStartingWithAtIsNotReadAsAFileOfArgumentsAsync()
    {
        string file = await this.CreateFileAsync("Foo.cs");
        string arguments = await this.CreateFileAsync("arguments.txt");
        await File.WriteAllTextAsync(path: arguments, contents: file, cancellationToken: this.CancellationToken());

        CommandLineResult result = await this.RunAsync(["@" + arguments]);

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        await this.AssertUnchangedAsync(file);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public async Task HelpListsInputsAndEveryOptionAsync(string option)
    {
        CommandLineResult result = await this.RunAsync([option]);

        Assert.Equal(expected: HELP_SHOWN, actual: result.ExitCode);
        AssertContainsAll(
            actual: result.Output,
            "Format C# source files and project files",
            "inputs",
            "--remove-suppressions",
            "--build-root",
            "--self-test",
            "--help",
            "--version"
        );
    }

    [Fact]
    public async Task HelpUsageShowsTheInstalledCommandNameAsync()
    {
        CommandLineResult result = await this.RunAsync(["--help"]);

        Assert.Contains(
            expected: "  cscleanup [<inputs>...] [options]",
            collection: result.Output.Split(Environment.NewLine),
            comparer: StringComparer.Ordinal
        );
    }

    [Fact]
    public async Task VersionShowsTheVersionAsync()
    {
        CommandLineResult result = await this.RunAsync(["--version"]);

        Assert.Equal(expected: SUCCESS, actual: result.ExitCode);
        Assert.Matches(expectedRegexPattern: "^[0-9]+\\.[0-9]+", actualString: result.Output);
    }

    [Theory]
    [InlineData("")]
    [InlineData("--bogus")]
    [InlineData("--build-root")]
    [InlineData("--remove-suppressions|{dir}/Foo.cs")]
    [InlineData("--build-root|{dir}/does-not-exist|{dir}/Foo.cs")]
    [InlineData("{dir}/does-not-exist.cs")]
    [InlineData("{dir}/readme.txt")]
    [InlineData("--build-root|{dir}|--build-root|{dir}|{dir}/Foo.cs")]
    [InlineData("--BUILD-ROOT|{dir}|{dir}/Foo.cs")]
    public async Task BadArgumentsExitWithErrorAndLeaveTheFileAloneAsync(string commandLine)
    {
        string file = await this.CreateFileAsync("Foo.cs");
        await this.CreateFileAsync("readme.txt");
        string[] args = commandLine
            .Replace(oldValue: "{dir}", newValue: this.TempFolder, comparisonType: StringComparison.Ordinal)
            .Split('|', StringSplitOptions.RemoveEmptyEntries);

        CommandLineResult result = await this.RunAsync(args);

        Assert.Equal(expected: ERROR, actual: result.ExitCode);
        await this.AssertUnchangedAsync(file);
    }

    // The same file, as a path relative to the current directory that starts with a folder called "-"
    private static string StartWithDash(string path)
    {
        return Path.Combine(
            path1: "-",
            path2: "..",
            path3: Path.GetRelativePath(relativeTo: Directory.GetCurrentDirectory(), path: path)
        );
    }

    private static void AssertContainsAll(string actual, params IReadOnlyList<string> expected)
    {
        Assert.All(collection: expected, action: text =>
            Assert.Contains(expectedSubstring: text, actualString: actual, StringComparison.Ordinal)
        );
    }

    private async Task AssertFormattedAsync(string path)
    {
        Assert.Equal(expected: FORMATTED_SOURCE, actual: await this.ReadFileAsync(path));
    }

    private async Task AssertUnchangedAsync(string path)
    {
        Assert.Equal(expected: UNFORMATTED_SOURCE, actual: await this.ReadFileAsync(path));
    }

    private Task<CommandLineResult> RunAsync(IReadOnlyList<string> args)
    {
        return RunAsync(
            args: args,
            configureServices: static services => services.AddServices(),
            cancellationToken: this.CancellationToken()
        );
    }

    private static async Task<CommandLineResult> RunAsync(
        IReadOnlyList<string> args,
        Action<IServiceCollection> configureServices,
        CancellationToken cancellationToken
    )
    {
        await using (StringWriter output = new())
        await using (StringWriter error = new())
        {
            int exitCode = await CommandLineRunner.RunAsync(
                args: args,
                configureServices: configureServices,
                output: output,
                error: error,
                cancellationToken: cancellationToken
            );

            return new(ExitCode: exitCode, Output: output.ToString(), Error: error.ToString());
        }
    }

    private async Task<string> CreateFileAsync(string relativePath)
    {
        string fullPath = Path.Combine(path1: this.TempFolder, path2: relativePath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath) ?? this.TempFolder);

        await File.WriteAllTextAsync(
            path: fullPath,
            contents: UNFORMATTED_SOURCE,
            cancellationToken: this.CancellationToken()
        );

        return fullPath;
    }

    private Task<string> ReadFileAsync(string path)
    {
        return File.ReadAllTextAsync(path: path, cancellationToken: this.CancellationToken());
    }

    [DebuggerDisplay("{ExitCode}")]
    private sealed record CommandLineResult(int ExitCode, string Output, string Error);

    // Cancels the run part way through a file, as Ctrl+C would, and changes the file if it is not told about it.
    private sealed class CancellingReformatter : ISourceFileReformatter
    {
        private readonly CancellationTokenSource _cancellationTokenSource;

        public CancellingReformatter(CancellationTokenSource cancellationTokenSource)
        {
            this._cancellationTokenSource = cancellationTokenSource;
        }

        public async ValueTask<string> ReformatAsync(
            string fileName,
            string content,
            CancellationToken cancellationToken
        )
        {
            await this._cancellationTokenSource.CancelAsync();
            cancellationToken.ThrowIfCancellationRequested();

            return "public class NotCancelled { }";
        }
    }
}
