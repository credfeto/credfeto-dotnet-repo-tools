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
            // Sort order: alphabetical, ascending, case-insensitive
            ShouldRecursePredicate = static (ref entry) => entry.FileName is not (".git" or "bin" or "obj"),
            ShouldIncludePredicate = (ref entry) =>
                !entry.IsDirectory && MatchesAny(searchPatterns: searchPatterns, fileName: entry.FileName),
        };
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
