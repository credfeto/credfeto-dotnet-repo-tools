using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Enumeration;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;

namespace Credfeto.DotNet.Repo.Tools.Build.Services;

public sealed class DotNetFilesDetector : IDotNetFilesDetector
{
    // Matches what Directory.GetFiles did before pruning: case-insensitive on Windows/macOS, case-sensitive on Linux
    private static readonly bool IgnoreFileNameCase = OperatingSystem.IsWindows() || OperatingSystem.IsMacOS();

    private static readonly EnumerationOptions AllDirectoriesOptions = new()
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = false,
        AttributesToSkip = default,
    };

    public ValueTask<DotNetFiles> FindAsync(string baseFolder, CancellationToken cancellationToken)
    {
        string sourceFolder = BuildSourceFolder(baseFolder);

        if (!Directory.Exists(sourceFolder))
        {
            return ValueTask.FromResult(new DotNetFiles(SourceDirectory: baseFolder, [], []));
        }

        cancellationToken.ThrowIfCancellationRequested();

        // Sort order: alphabetical, ascending, case-insensitive (also the order the solutions are reported in)
        IReadOnlyList<string> foundSolutions = GetFiles(basePath: sourceFolder, "*.sln", "*.slnx");

        if (foundSolutions is [])
        {
            return ValueTask.FromResult(new DotNetFiles(SourceDirectory: sourceFolder, Solutions: foundSolutions, []));
        }

        cancellationToken.ThrowIfCancellationRequested();

        IReadOnlyList<string> foundProjects = GetFiles(basePath: sourceFolder, searchPattern: "*.csproj");

        return ValueTask.FromResult(
            new DotNetFiles(SourceDirectory: sourceFolder, Solutions: foundSolutions, Projects: foundProjects)
        );
    }

    private static string BuildSourceFolder(string baseFolder)
    {
        return Path.Combine(path1: baseFolder, path2: "src");
    }

    [SuppressMessage(
        category: "Roslynator.Analyzers",
        checkId: "RCS1231: Spans should be ref read-only",
        Justification = "Except when they're in a params parameter"
    )]
    private static IReadOnlyList<string> GetFiles(string basePath, params ReadOnlySpan<string> searchPatterns)
    {
        ImmutableArray<string> result = [];

        foreach (string pattern in searchPatterns)
        {
            IReadOnlyList<string> patternResults = GetFiles(basePath: basePath, searchPattern: pattern);

            if (patternResults is not [])
            {
                result = result.AddRange(patternResults);
            }
        }

        return result;
    }

    private static IReadOnlyList<string> GetFiles(string basePath, string searchPattern)
    {
        // Prune ignored folders while walking rather than filtering afterwards, so solutions and projects in
        // node_modules, build output, git metadata or worktree copies are never read or reported
        // Sort order: file system enumeration order
        return
        [
            .. new FileSystemEnumerable<string>(
                directory: basePath,
                transform: static (ref entry) => entry.ToSpecifiedFullPath(),
                options: AllDirectoriesOptions
            )
            {
                ShouldRecursePredicate = static (ref entry) => !IsIgnoredFolder(entry.FileName),
                ShouldIncludePredicate = (ref entry) =>
                    !entry.IsDirectory
                    && FileSystemName.MatchesSimpleExpression(
                        expression: searchPattern,
                        name: entry.FileName,
                        ignoreCase: IgnoreFileNameCase
                    ),
            },
        ];
    }

    private static bool IsIgnoredFolder(in ReadOnlySpan<char> folderName)
    {
        // Dot-prefixed folders (.git, .vs, .idea, .claude worktrees) are tooling or untracked copies, never where a solution or project lives,
        // and build output folders are matched case-insensitively so Bin and Obj from case-insensitive tooling are pruned too
        // Sort order: alphabetical, ascending, case-insensitive
        return folderName is ['.', ..]
            || folderName.Equals(other: "bin", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: "node_modules", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: "obj", comparisonType: StringComparison.OrdinalIgnoreCase);
    }
}
