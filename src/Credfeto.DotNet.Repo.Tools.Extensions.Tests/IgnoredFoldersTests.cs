using FunFair.Test.Common;
using Xunit;

namespace Credfeto.DotNet.Repo.Tools.Extensions.Tests;

public sealed class IgnoredFoldersTests : TestBase
{
    [Theory]
    [InlineData(".claude")]
    [InlineData(".git")]
    [InlineData(".github")]
    [InlineData("Bin")]
    [InlineData("bin")]
    [InlineData("NODE_MODULES")]
    [InlineData("node_modules")]
    [InlineData("OBJ")]
    [InlineData("obj")]
    public static void IsIgnoredShouldBeTrueForIgnoredFolder(string folderName)
    {
        Assert.True(IgnoredFolders.IsIgnored(folderName), userMessage: folderName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("binary")]
    [InlineData("my.bin")]
    [InlineData("node_modules2")]
    [InlineData("objects")]
    [InlineData("src")]
    public static void IsIgnoredShouldBeFalseForOtherFolder(string folderName)
    {
        Assert.False(IgnoredFolders.IsIgnored(folderName), userMessage: folderName);
    }
}
