using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Credfeto.DotNet.Repo.Tools.Dependencies.Helpers;

public static class ProjectSourceFiles
{
    // Sort order: primary separator, then the alternate separator
    private static readonly char[] DirectorySeparators = [Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar];

    public static IReadOnlyList<string> Find(string projectFolder, string searchPattern)
    {
        // Sort order: file system enumeration order
        return
        [
            .. Directory
                .EnumerateFiles(
                    path: projectFolder,
                    searchPattern: searchPattern,
                    searchOption: SearchOption.AllDirectories
                )
                .Where(file => !IsInIgnoredFolder(projectFolder: projectFolder, file: file)),
        ];
    }

    public static bool IsInIgnoredFolder(string projectFolder, string file)
    {
        string? relativeFolder = Path.GetDirectoryName(Path.GetRelativePath(relativeTo: projectFolder, path: file));

        if (string.IsNullOrEmpty(relativeFolder))
        {
            return false;
        }

        return relativeFolder
            .Split(separator: DirectorySeparators, options: StringSplitOptions.RemoveEmptyEntries)
            .Any(IsIgnoredFolderName);
    }

    private static bool IsIgnoredFolderName(string folderName)
    {
        // Dot-prefixed folders (.vs, .idea, .claude worktrees) are tooling or untracked copies of the source that the SDK
        // never compiles, and build output folders are matched case-insensitively so Bin and Obj are skipped too
        // Sort order: alphabetical, ascending, case-insensitive
        return folderName is ['.', ..]
            || StringComparer.OrdinalIgnoreCase.Equals(x: folderName, y: "bin")
            || StringComparer.OrdinalIgnoreCase.Equals(x: folderName, y: "node_modules")
            || StringComparer.OrdinalIgnoreCase.Equals(x: folderName, y: "obj");
    }
}
