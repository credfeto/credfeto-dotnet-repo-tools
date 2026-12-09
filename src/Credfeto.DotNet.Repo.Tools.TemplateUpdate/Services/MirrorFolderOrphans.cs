using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;

public static class MirrorFolderOrphans
{
    private const string GIT_FOLDER = ".git";
    private const string PROTECTED_FOLDER = "ai/local";

    private static readonly EnumerationOptions RepoEnumerationOptions = new()
    {
        RecurseSubdirectories = true,
        AttributesToSkip = FileAttributes.ReparsePoint,
        IgnoreInaccessible = false,
        MatchType = MatchType.Simple,
    };

    public static IReadOnlyList<string> Find(string templateFolder, string repoFolder, string folderPath)
    {
        string templateMirrorFolder = Path.GetFullPath(Path.Combine(path1: templateFolder, path2: folderPath));
        string repoRoot = Path.GetFullPath(repoFolder);
        string repoMirrorFolder = Path.GetFullPath(Path.Combine(path1: repoRoot, path2: folderPath));

        if (!Directory.Exists(templateMirrorFolder) || !Directory.Exists(repoMirrorFolder))
        {
            return [];
        }

        HashSet<string> templateFiles = Directory
            .EnumerateFiles(path: templateMirrorFolder, searchPattern: "*", searchOption: SearchOption.AllDirectories)
            .Select(file => ToRelativePath(baseFolder: templateMirrorFolder, fullPath: file))
            .ToHashSet(StringComparer.Ordinal);

        if (templateFiles.Count == 0)
        {
            return [];
        }

        // Sort order: ordinal by repo-relative path
        return
        [
            .. Directory
                .EnumerateFiles(path: repoMirrorFolder, searchPattern: "*", enumerationOptions: RepoEnumerationOptions)
                .Where(file => !templateFiles.Contains(ToRelativePath(baseFolder: repoMirrorFolder, fullPath: file)))
                .Select(file => ToRelativePath(baseFolder: repoRoot, fullPath: file))
                .Where(IsDeletable)
                .Order(StringComparer.Ordinal),
        ];
    }

    public static void Delete(string repoFolder, IEnumerable<string> files)
    {
        string repoRoot = Path.TrimEndingDirectorySeparator(Path.GetFullPath(repoFolder));
        string repoRootWithSeparator = repoRoot + Path.DirectorySeparatorChar;

        foreach (string file in files)
        {
            string fullPath = Path.GetFullPath(Path.Combine(path1: repoRoot, path2: file));

            if (!fullPath.StartsWith(value: repoRootWithSeparator, comparisonType: StringComparison.Ordinal))
            {
                throw new ArgumentException(
                    message: $"Path escapes the repository: '{file}'",
                    paramName: nameof(files)
                );
            }

            File.Delete(fullPath);

            RemoveEmptyParentFolders(repoRoot: repoRoot, fullPath: fullPath);
        }
    }

    private static void RemoveEmptyParentFolders(string repoRoot, string fullPath)
    {
        for (
            string? folder = Path.GetDirectoryName(fullPath);
            !string.IsNullOrEmpty(folder)
                && folder.Length > repoRoot.Length
                && !Directory.EnumerateFileSystemEntries(folder).Any();
            folder = Path.GetDirectoryName(folder)
        )
        {
            Directory.Delete(folder);
        }
    }

    private static bool IsDeletable(string repoRelativePath)
    {
        if (repoRelativePath.Split('/').Contains(value: GIT_FOLDER, comparer: StringComparer.Ordinal))
        {
            return false;
        }

        return !StringComparer.Ordinal.Equals(x: repoRelativePath, y: PROTECTED_FOLDER)
            && !repoRelativePath.StartsWith(value: PROTECTED_FOLDER + "/", comparisonType: StringComparison.Ordinal);
    }

    private static string ToRelativePath(string baseFolder, string fullPath)
    {
        return Path.GetRelativePath(relativeTo: baseFolder, path: fullPath)
            .Replace(oldChar: Path.DirectorySeparatorChar, newChar: '/');
    }
}
