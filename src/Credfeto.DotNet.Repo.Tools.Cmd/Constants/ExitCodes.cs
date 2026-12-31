namespace Credfeto.DotNet.Repo.Tools.Cmd.Constants;

internal static class ExitCodes
{
    public const int Success = 0;
    public const int Error = 1;

    // Callers already rely on -h/--help exiting with 129 rather than 0.
    public const int HelpShown = 129;

    // The usual exit code for a process stopped by Ctrl+C.
    public const int Cancelled = 130;
}
