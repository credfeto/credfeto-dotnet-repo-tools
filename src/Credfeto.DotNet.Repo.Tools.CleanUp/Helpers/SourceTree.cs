using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Enumeration;

namespace Credfeto.DotNet.Repo.Tools.CleanUp.Helpers;

public static class SourceTree
{
    private static readonly EnumerationOptions RecursiveOptions = new()
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = true,
        AttributesToSkip = default,
    };

    public static IEnumerable<string> EnumerateFiles(string directory, IReadOnlyList<string> searchPatterns)
    {
        return new FileSystemEnumerable<string>(
            directory: directory,
            transform: static (ref entry) => entry.ToSpecifiedFullPath(),
            options: RecursiveOptions
        )
        {
            ShouldRecursePredicate = static (ref entry) => !IsExcludedFolder(entry.FileName),
            ShouldIncludePredicate = (ref entry) =>
                !entry.IsDirectory && MatchesAny(searchPatterns: searchPatterns, fileName: entry.FileName),
        };
    }

    private static bool IsExcludedFolder(in ReadOnlySpan<char> folderName)
    {
        // Dot-prefixed folders (.git, .vs, .idea, .claude worktrees) are tooling or untracked copies of the source,
        // and build output folders are matched case-insensitively so Bin and Obj from case-insensitive tooling are pruned too
        // Sort order: alphabetical, ascending, case-insensitive
        return folderName is ['.', ..]
            || folderName.Equals(other: "bin", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: "node_modules", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: "obj", comparisonType: StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesAny(IReadOnlyList<string> searchPatterns, ReadOnlySpan<char> fileName)
    {
        foreach (string searchPattern in searchPatterns)
        {
            if (FileSystemName.MatchesSimpleExpression(expression: searchPattern, name: fileName, ignoreCase: true))
            {
                return true;
            }
        }

        return false;
    }
}
