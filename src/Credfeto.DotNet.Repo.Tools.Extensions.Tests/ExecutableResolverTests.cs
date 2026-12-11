using System;
using System.IO;
using System.Threading.Tasks;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Extensions.Tests;

public sealed class ExecutableResolverTests : LoggingFolderCleanupTestBase
{
    private const string TOOL = "example-tool";

    public ExecutableResolverTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task FindReturnsFirstMatchingDirectoryOnSearchPathAsync()
    {
        string first = this.CreateDirectory("first");
        string second = this.CreateDirectory("second");
        string third = this.CreateDirectory("third");
        string expected = await this.CreateExecutableAsync(directory: second, name: TOOL);
        await this.CreateExecutableAsync(directory: third, name: TOOL);

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: JoinPath(first, second, third),
            extensions: []
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public void FindReturnsNullWhenNotOnSearchPath()
    {
        string first = this.CreateDirectory("first");

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: first,
            extensions: []
        );

        Assert.Null(actual);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public static void FindReturnsNullWhenSearchPathIsEmpty(string? searchPath)
    {
        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: searchPath,
            extensions: []
        );

        Assert.Null(actual);
    }

    [Fact]
    public async Task FindIgnoresRelativeSearchPathEntriesAsync()
    {
        string relative = Path.GetRelativePath(
            relativeTo: Environment.CurrentDirectory,
            path: this.CreateDirectory("relative")
        );
        await this.CreateExecutableAsync(directory: Path.GetFullPath(relative), name: TOOL);

        Assert.False(Path.IsPathFullyQualified(relative), userMessage: "Test directory should be relative");

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: relative,
            extensions: []
        );

        Assert.Null(actual);
    }

    [Fact]
    public async Task FindIgnoresDirectoriesWithTheExecutableNameAsync()
    {
        string first = this.CreateDirectory("first");
        string second = this.CreateDirectory("second");
        Directory.CreateDirectory(Path.Combine(path1: first, path2: TOOL));
        string expected = await this.CreateExecutableAsync(directory: second, name: TOOL);

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: JoinPath(first, second),
            extensions: []
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public async Task FindIgnoresFilesWithoutExecutePermissionAsync()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), reason: "Windows has no execute permission bits");

        string first = this.CreateDirectory("first");
        string second = this.CreateDirectory("second");
        string notExecutable = await this.CreateFileAsync(
            directory: first,
            name: TOOL,
            mode: UnixFileMode.UserRead | UnixFileMode.UserWrite
        );
        string expected = await this.CreateExecutableAsync(directory: second, name: TOOL);

        Assert.True(File.Exists(notExecutable), userMessage: notExecutable);

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: JoinPath(first, second),
            extensions: []
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public async Task FindAppendsExtensionsInPriorityOrderAsync()
    {
        string first = this.CreateDirectory("first");
        await this.CreateExecutableAsync(directory: first, name: TOOL);
        await this.CreateExecutableAsync(directory: first, name: TOOL + ".cmd");
        string expected = await this.CreateExecutableAsync(directory: first, name: TOOL + ".exe");

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: null,
            searchPath: first,
            extensions: [".com", ".exe", ".cmd"]
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public async Task FindDoesNotAppendExtensionsWhenExecutableHasOneAsync()
    {
        string first = this.CreateDirectory("first");
        await this.CreateExecutableAsync(directory: first, name: TOOL + ".bat.exe");
        string expected = await this.CreateExecutableAsync(directory: first, name: TOOL + ".bat");

        string? actual = ExecutableResolver.Find(
            executable: TOOL + ".bat",
            overridePath: null,
            searchPath: first,
            extensions: [".exe"]
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public async Task FindReturnsExecutableUnchangedWhenItContainsADirectoryAsync()
    {
        string first = this.CreateDirectory("first");
        await this.CreateExecutableAsync(directory: first, name: TOOL);
        string executable = Path.Combine(path1: "some-folder", path2: TOOL);

        string? actual = ExecutableResolver.Find(
            executable: executable,
            overridePath: null,
            searchPath: first,
            extensions: []
        );

        Assert.Equal(expected: executable, actual: actual);
    }

    [Fact]
    public async Task FindPrefersUsableOverrideAsync()
    {
        string first = this.CreateDirectory("first");
        string overrideFolder = this.CreateDirectory("override");
        await this.CreateExecutableAsync(directory: first, name: TOOL);
        string expected = await this.CreateExecutableAsync(directory: overrideFolder, name: "custom-tool");

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: expected,
            searchPath: first,
            extensions: []
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public async Task FindIgnoresOverrideThatDoesNotExistAsync()
    {
        string first = this.CreateDirectory("first");
        string expected = await this.CreateExecutableAsync(directory: first, name: TOOL);

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: Path.Combine(path1: this.TempFolder, path2: "missing", path3: TOOL),
            searchPath: first,
            extensions: []
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Fact]
    public async Task FindIgnoresRelativeOverrideAsync()
    {
        string first = this.CreateDirectory("first");
        string expected = await this.CreateExecutableAsync(directory: first, name: TOOL);
        string relative = Path.GetRelativePath(relativeTo: Environment.CurrentDirectory, path: expected);

        Assert.False(Path.IsPathFullyQualified(relative), userMessage: "Override should be relative");

        string? actual = ExecutableResolver.Find(
            executable: TOOL,
            overridePath: relative,
            searchPath: first,
            extensions: []
        );

        Assert.Equal(expected: expected, actual: actual);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public static void ParseExecutableExtensionsUsesWindowsDefaultsWhenUnset(string? pathExt)
    {
        Assert.Equal(
            expected: [".COM", ".EXE", ".BAT", ".CMD"],
            actual: ExecutableResolver.ParseExecutableExtensions(pathExt)
        );
    }

    [Fact]
    public void ParseExecutableExtensionsSplitsPathExt()
    {
        Assert.Equal(expected: [".EXE", ".PS1"], actual: ExecutableResolver.ParseExecutableExtensions(" .EXE ;;.PS1;"));
    }

    [Fact]
    public void ResolveReturnsFullPathForExecutableOnPath()
    {
        Assert.SkipWhen(OperatingSystem.IsWindows(), reason: "Relies on sh being on PATH");

        string actual = ExecutableResolver.Resolve("sh");

        Assert.True(Path.IsPathFullyQualified(actual), userMessage: actual);
        Assert.Equal(expected: "sh", actual: Path.GetFileName(actual));
        Assert.True(File.Exists(actual), userMessage: actual);
    }

    [Fact]
    public void ResolveReturnsBareNameWhenNotFound()
    {
        string executable = "missing-" + Guid.NewGuid().ToString("N");

        string actual = ExecutableResolver.Resolve(executable);

        Assert.Equal(expected: executable, actual: actual);
    }

    [Fact]
    public async Task ResolveUsesOverrideVariableWhenSetAsync()
    {
        string variable = "CREDFETO_TEST_OVERRIDE_" + Guid.NewGuid().ToString("N");
        string expected = await this.CreateExecutableAsync(directory: this.CreateDirectory("override"), name: TOOL);
        Environment.SetEnvironmentVariable(variable: variable, value: expected);

        try
        {
            string actual = ExecutableResolver.Resolve(executable: TOOL, overrideVariable: variable);

            Assert.Equal(expected: expected, actual: actual);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable: variable, value: null);
        }
    }

    [Fact]
    public async Task ResolveCachesFirstResolutionAsync()
    {
        string variable = "CREDFETO_TEST_OVERRIDE_" + Guid.NewGuid().ToString("N");
        string first = await this.CreateExecutableAsync(directory: this.CreateDirectory("first"), name: TOOL);
        string second = await this.CreateExecutableAsync(directory: this.CreateDirectory("second"), name: TOOL);

        try
        {
            Environment.SetEnvironmentVariable(variable: variable, value: first);
            string initial = ExecutableResolver.Resolve(executable: TOOL, overrideVariable: variable);

            Environment.SetEnvironmentVariable(variable: variable, value: second);
            string repeated = ExecutableResolver.Resolve(executable: TOOL, overrideVariable: variable);

            Assert.Equal(expected: first, actual: initial);
            Assert.Equal(expected: first, actual: repeated);
        }
        finally
        {
            Environment.SetEnvironmentVariable(variable: variable, value: null);
        }
    }

    [Fact]
    public void ResolveFallsBackToBareNameWhenOverrideVariableIsUnset()
    {
        string variable = "CREDFETO_TEST_OVERRIDE_" + Guid.NewGuid().ToString("N");
        string executable = "missing-" + Guid.NewGuid().ToString("N");

        string actual = ExecutableResolver.Resolve(executable: executable, overrideVariable: variable);

        Assert.Equal(expected: executable, actual: actual);
    }

    private string CreateDirectory(string name)
    {
        string directory = Path.Combine(path1: this.TempFolder, path2: name);
        Directory.CreateDirectory(directory);

        return directory;
    }

    private Task<string> CreateExecutableAsync(string directory, string name)
    {
        return this.CreateFileAsync(
            directory: directory,
            name: name,
            mode: UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute
        );
    }

    private async Task<string> CreateFileAsync(string directory, string name, UnixFileMode mode)
    {
        string path = Path.Combine(path1: directory, path2: name);
        await File.WriteAllTextAsync(path: path, contents: "#!/bin/sh\n", cancellationToken: this.CancellationToken());

        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(path: path, mode: mode);
        }

        return path;
    }

    private static string JoinPath(params string[] directories)
    {
        return string.Join(separator: Path.PathSeparator, value: directories);
    }
}
