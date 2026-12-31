using System;
using System.IO.Enumeration;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Tests.Services;

// The subset of minimatch (with dot: true, the default in actions/labeler) that the generated globs use.
internal static class LabelerGlob
{
    private const char SEPARATOR = '/';
    private const char NEGATION = '!';
    private const string GLOB_STAR = "**";

    public static bool IsMatch(string glob, string fileName)
    {
        return glob is [NEGATION, ..]
            ? !IsPathMatch(glob: glob[1..], fileName: fileName)
            : IsPathMatch(glob: glob, fileName: fileName);
    }

    private static bool IsPathMatch(string glob, string fileName)
    {
        return IsSegmentsMatch(globs: glob.Split(SEPARATOR), segments: fileName.Split(SEPARATOR));
    }

    private static bool IsSegmentsMatch(in ReadOnlySpan<string> globs, in ReadOnlySpan<string> segments)
    {
        if (globs.IsEmpty)
        {
            return segments.IsEmpty;
        }

        if (StringComparer.Ordinal.Equals(x: globs[0], y: GLOB_STAR))
        {
            return IsSegmentsMatch(globs: globs[1..], segments: segments)
                || !segments.IsEmpty && IsSegmentsMatch(globs: globs, segments: segments[1..]);
        }

        return !segments.IsEmpty
            && FileSystemName.MatchesSimpleExpression(expression: globs[0], name: segments[0], ignoreCase: false)
            && IsSegmentsMatch(globs: globs[1..], segments: segments[1..]);
    }
}
