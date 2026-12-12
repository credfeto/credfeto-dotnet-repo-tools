using System;

namespace Credfeto.DotNet.Repo.Tools.Extensions;

public static class IgnoredFolders
{
    public static bool IsIgnored(in ReadOnlySpan<char> folderName)
    {
        // Dot-prefixed folders (.git, .vs, .idea, .claude worktrees) are tooling or untracked copies of the source,
        // and build output folders are matched case-insensitively so Bin and Obj from case-insensitive tooling are skipped too
        // Sort order: alphabetical, ascending, case-insensitive
        return folderName is ['.', ..]
            || folderName.Equals(other: "bin", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: "node_modules", comparisonType: StringComparison.OrdinalIgnoreCase)
            || folderName.Equals(other: "obj", comparisonType: StringComparison.OrdinalIgnoreCase);
    }
}
