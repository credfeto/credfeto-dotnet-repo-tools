using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;

internal static class FixtureWriter
{
    public static async ValueTask<string> WriteAsync(
        string folder,
        string fileName,
        string content,
        CancellationToken cancellationToken
    )
    {
        string path = Path.Combine(path1: folder, path2: fileName);

        string? directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(path: path, contents: content, cancellationToken: cancellationToken);

        return path;
    }

    public static async ValueTask WriteIsolationFilesAsync(string folder, CancellationToken cancellationToken)
    {
        // Stops MSBuild walking up from the temporary folder into the repository's own build configuration.
        await WriteAsync(
            folder: folder,
            fileName: "Directory.Build.props",
            content: Fixtures.EmptyMsBuildProject,
            cancellationToken: cancellationToken
        );
        await WriteAsync(
            folder: folder,
            fileName: "Directory.Build.targets",
            content: Fixtures.EmptyMsBuildProject,
            cancellationToken: cancellationToken
        );
        await WriteAsync(
            folder: folder,
            fileName: "Directory.Packages.props",
            content: Fixtures.EmptyMsBuildProject,
            cancellationToken: cancellationToken
        );
    }
}
