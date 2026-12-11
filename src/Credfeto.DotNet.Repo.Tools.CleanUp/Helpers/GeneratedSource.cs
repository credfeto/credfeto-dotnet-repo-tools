using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Credfeto.DotNet.Repo.Tools.CleanUp.Helpers;

public static class GeneratedSource
{
    // Matched case-insensitively so Bin, Obj and Node_Modules from case-insensitive tooling are treated as generated too
    // Sort order: alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> IgnoredFolderMarkers =
    [
        Path.DirectorySeparatorChar + "bin" + Path.DirectorySeparatorChar,
        Path.DirectorySeparatorChar + "node_modules" + Path.DirectorySeparatorChar,
        Path.DirectorySeparatorChar + "obj" + Path.DirectorySeparatorChar,
    ];

    // Sort order: alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> GeneratedMarkers =
    [
        ".generated.",
        Path.DirectorySeparatorChar + "generated" + Path.DirectorySeparatorChar,
    ];

    public static bool IsNonGenerated(string filename)
    {
        return !IsGenerated(filename);
    }

    public static bool IsGenerated(string filename)
    {
        return IgnoredFolderMarkers.Any(x =>
                filename.Contains(value: x, comparisonType: StringComparison.OrdinalIgnoreCase)
            ) || GeneratedMarkers.Any(x => filename.Contains(value: x, comparisonType: StringComparison.Ordinal));
    }
}
