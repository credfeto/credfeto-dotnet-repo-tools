using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.Enumeration;
using System.Linq;
using Credfeto.DotNet.Repo.Tools.Extensions;
using Credfeto.Extensions.Linq;

namespace Credfeto.DotNet.Repo.Tools.Models;

public static class RepoContextExtensions
{
    private const string TEMPLATE_REPO_SUFFIX = "-template";
    private const string GIT_SUFFIX = ".git";

    private static readonly EnumerationOptions AllDirectoriesOptions = new()
    {
        RecurseSubdirectories = true,
        IgnoreInaccessible = false,
        AttributesToSkip = default,
    };

    public static bool IsTemplateRepo(this in RepoContext repoContext)
    {
        ReadOnlySpan<char> repoName = repoContext.ClonePath.AsSpan().TrimEnd('/');

        if (repoName.EndsWith(value: GIT_SUFFIX, comparisonType: StringComparison.OrdinalIgnoreCase))
        {
            repoName = repoName[..^GIT_SUFFIX.Length];
        }

        return repoName.EndsWith(value: TEMPLATE_REPO_SUFFIX, comparisonType: StringComparison.OrdinalIgnoreCase);
    }

    public static bool HasSubModules(this in RepoContext repoContext)
    {
        return repoContext.Repository.HasSubmodules;
    }

    public static bool HasDockerFiles(
        this in RepoContext repoContext,
        [NotNullWhen(true)] out IReadOnlyList<string>? directories
    )
    {
        return repoContext.HasDependabotDirectoriesContaining(
            fileName: "Dockerfile",
            shouldRecurse: ShouldRecurseIncludingContainerAndScriptFolders,
            directories: out directories
        );
    }

    public static bool HasPython(
        this in RepoContext repoContext,
        [NotNullWhen(true)] out IReadOnlyList<string>? directories
    )
    {
        return repoContext.HasDependabotDirectoriesContaining(
            fileName: "requirements.txt",
            shouldRecurse: ShouldRecurseIncludingContainerAndScriptFolders,
            directories: out directories
        );
    }

    public static bool HasNonStandardGithubActions(this in RepoContext repoContext, string templatePath)
    {
        string templateActionsPath = Path.Combine(path1: templatePath, path2: ".github", path3: "actions");
        string repoActionsPath = Path.Combine(path1: repoContext.WorkingDirectory, path2: ".github", path3: "actions");

        string templateWorkflowsPath = Path.Combine(path1: templatePath, path2: ".github", path3: "workflows");
        string repoWorkflowsPath = Path.Combine(
            path1: repoContext.WorkingDirectory,
            path2: ".github",
            path3: "workflows"
        );

        return HasAdditionalFiles(templatePath: templateActionsPath, repoPath: repoActionsPath, searchPattern: "*.yml")
            || HasAdditionalFiles(
                templatePath: templateWorkflowsPath,
                repoPath: repoWorkflowsPath,
                searchPattern: "*.yml"
            );
    }

    private static bool HasAdditionalFiles(string templatePath, string repoPath, string searchPattern)
    {
        if (!Directory.Exists(repoPath))
        {
            return false;
        }

        if (!Directory.Exists(templatePath))
        {
            return true;
        }

        IEnumerable<string> repoFiles = GetFiles(basePath: repoPath, searchPattern: searchPattern)
            .WithoutPrefix(repoPath.Length);
        IEnumerable<string> templateFiles = GetFiles(basePath: templatePath, searchPattern: searchPattern)
            .WithoutPrefix(templatePath.Length);

        return repoFiles.Except(second: templateFiles, comparer: StringComparer.Ordinal).Any();
    }

    private static IEnumerable<string> GetFiles(string basePath, string searchPattern)
    {
        return Directory.EnumerateFiles(
            path: basePath,
            searchPattern: searchPattern,
            searchOption: SearchOption.AllDirectories
        );
    }

    private static IEnumerable<string> GetDirectoriesOfFiles(this IEnumerable<string> source)
    {
        return source.Select(Path.GetDirectoryName).RemoveNulls().Distinct(StringComparer.Ordinal);
    }

    private static IEnumerable<string> WithoutPrefix(this IEnumerable<string> source, int prefix)
    {
        return source.Select(file => file[prefix..]);
    }

    private static string NormalizeDependabotDirectory(string relativeDirectory)
    {
        string normalized = relativeDirectory.Replace(oldChar: Path.DirectorySeparatorChar, newChar: '/');

        return normalized.Length == 0 ? "/" : normalized;
    }

    public static bool HasNpmAndYarn(
        this in RepoContext repoContext,
        [NotNullWhen(true)] out IReadOnlyList<string>? directories
    )
    {
        return repoContext.HasDependabotDirectoriesContaining(
            fileName: "package.json",
            shouldRecurse: ShouldRecurseOutsideIgnoredFolders,
            directories: out directories
        );
    }

    public static bool HasGlobalJson(
        this in RepoContext repoContext,
        [NotNullWhen(true)] out IReadOnlyList<string>? directories
    )
    {
        return repoContext.HasDependabotDirectoriesContaining(
            fileName: "global.json",
            shouldRecurse: ShouldRecurseOutsideIgnoredFolders,
            directories: out directories
        );
    }

    private static bool HasDependabotDirectoriesContaining(
        this in RepoContext repoContext,
        string fileName,
        FileSystemEnumerable<string>.FindPredicate shouldRecurse,
        [NotNullWhen(true)] out IReadOnlyList<string>? directories
    )
    {
        // Sort order: ordinal by Dependabot directory, so the generated dependabot.yml is stable between runs
        IReadOnlyList<string> dirs =
        [
            .. repoContext
                .FindFilesNamed(fileName: fileName, shouldRecurse: shouldRecurse)
                .GetDirectoriesOfFiles()
                .WithoutPrefix(repoContext.WorkingDirectory.Length)
                .Select(NormalizeDependabotDirectory)
                .Order(StringComparer.Ordinal),
        ];

        return HasAnyDirectories(dirs: dirs, directories: out directories);
    }

    private static IEnumerable<string> FindFilesNamed(
        this in RepoContext repoContext,
        string fileName,
        FileSystemEnumerable<string>.FindPredicate shouldRecurse
    )
    {
        // Prune folders while walking rather than filtering afterwards, so folders shouldRecurse rejects are never read
        return new FileSystemEnumerable<string>(
            directory: repoContext.WorkingDirectory,
            transform: static (ref entry) => entry.ToSpecifiedFullPath(),
            options: AllDirectoriesOptions
        )
        {
            ShouldRecursePredicate = shouldRecurse,
            ShouldIncludePredicate = (ref entry) =>
                !entry.IsDirectory && entry.FileName.Equals(other: fileName, comparisonType: StringComparison.Ordinal),
        };
    }

    private static bool ShouldRecurseOutsideIgnoredFolders(ref FileSystemEntry entry)
    {
        // Dot-prefixed folders such as .github are never a Dependabot directory for these ecosystems
        return !IgnoredFolders.IsIgnored(entry.FileName);
    }

    private static bool ShouldRecurseIncludingContainerAndScriptFolders(ref FileSystemEntry entry)
    {
        // Docker and Python files legitimately live in .devcontainer and .github (container actions, workflow scripts)
        return IsContainerOrScriptToolingFolder(entry.FileName) || !IgnoredFolders.IsIgnored(entry.FileName);
    }

    private static bool IsContainerOrScriptToolingFolder(in ReadOnlySpan<char> folderName)
    {
        // Sort order: alphabetical, ascending, case-insensitive
        return folderName.Equals(other: ".devcontainer", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: ".github", comparisonType: StringComparison.OrdinalIgnoreCase);
    }

    private static bool HasAnyDirectories(
        IReadOnlyList<string> dirs,
        [NotNullWhen(true)] out IReadOnlyList<string>? directories
    )
    {
        if (dirs is [])
        {
            directories = null;

            return false;
        }

        directories = dirs;

        return true;
    }
}
