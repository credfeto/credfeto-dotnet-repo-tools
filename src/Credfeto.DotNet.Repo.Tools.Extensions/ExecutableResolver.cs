using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NonBlocking;

namespace Credfeto.DotNet.Repo.Tools.Extensions;

public static class ExecutableResolver
{
    private const UnixFileMode ANY_EXECUTE =
        UnixFileMode.UserExecute | UnixFileMode.GroupExecute | UnixFileMode.OtherExecute;

    // Sort order: Priority, highest first (first match wins); matches the Windows default PATHEXT order
    private static readonly IReadOnlyList<string> DefaultWindowsExtensions = [".COM", ".EXE", ".BAT", ".CMD"];

    private static readonly ConcurrentDictionary<(string Executable, string? OverrideVariable), string> Cache = new();

    public static string Resolve(string executable)
    {
        return ResolveCached((executable, null));
    }

    public static string Resolve(string executable, string overrideVariable)
    {
        return ResolveCached((executable, overrideVariable));
    }

    private static string ResolveCached((string Executable, string? OverrideVariable) key)
    {
        if (Cache.TryGetValue(key: key, out string? cached))
        {
            return cached;
        }

        string resolved = ResolveUncached(key);

        return Cache.TryAdd(key: key, value: resolved) ? resolved : Cache[key];
    }

    public static string? Find(
        string executable,
        string? overridePath,
        string? searchPath,
        IReadOnlyList<string> extensions
    )
    {
        if (IsUsableOverride(overridePath))
        {
            return overridePath;
        }

        if (executable.IndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]) >= 0)
        {
            return executable;
        }

        if (string.IsNullOrWhiteSpace(searchPath))
        {
            return null;
        }

        IReadOnlyList<string> candidateNames = CandidateNames(executable: executable, extensions: extensions);

        return searchPath
            .Split(
                separator: Path.PathSeparator,
                options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
            )
            .Where(Path.IsPathFullyQualified)
            .SelectMany(directory => candidateNames.Select(name => Path.Combine(path1: directory, path2: name)))
            .FirstOrDefault(IsExecutableFile);
    }

    public static IReadOnlyList<string> ParseExecutableExtensions(string? pathExt)
    {
        if (string.IsNullOrWhiteSpace(pathExt))
        {
            return DefaultWindowsExtensions;
        }

        return pathExt.Split(
            separator: ';',
            options: StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );
    }

    private static string ResolveUncached((string Executable, string? OverrideVariable) key)
    {
        string? overridePath = key.OverrideVariable is null
            ? null
            : Environment.GetEnvironmentVariable(key.OverrideVariable);

        return Find(
            executable: key.Executable,
            overridePath: overridePath,
            searchPath: Environment.GetEnvironmentVariable("PATH"),
            extensions: OperatingSystem.IsWindows()
                ? ParseExecutableExtensions(Environment.GetEnvironmentVariable("PATHEXT"))
                : []
        ) ?? key.Executable;
    }

    private static bool IsUsableOverride(string? overridePath)
    {
        return !string.IsNullOrWhiteSpace(overridePath)
            && Path.IsPathFullyQualified(overridePath)
            && IsExecutableFile(overridePath);
    }

    private static IReadOnlyList<string> CandidateNames(string executable, IReadOnlyList<string> extensions)
    {
        if (extensions is [] || Path.HasExtension(executable))
        {
            return [executable];
        }

        return [.. extensions.Select(extension => executable + extension)];
    }

    private static bool IsExecutableFile(string path)
    {
        if (!File.Exists(path))
        {
            return false;
        }

        return OperatingSystem.IsWindows() || (File.GetUnixFileMode(path) & ANY_EXECUTE) != UnixFileMode.None;
    }
}
