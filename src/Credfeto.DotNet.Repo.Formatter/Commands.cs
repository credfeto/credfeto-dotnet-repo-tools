using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using Cocona;
using Cocona.Application;
using Credfeto.DotNet.Repo.Formatter.LoggingExtensions;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.CleanUp;
using Credfeto.DotNet.Repo.Tools.CleanUp.Helpers;
using Credfeto.DotNet.Repo.Tools.Extensions;
using Microsoft.Extensions.FileSystemGlobbing;
using Microsoft.Extensions.Logging;

namespace Credfeto.DotNet.Repo.Formatter;

public sealed class Commands
{
    private static readonly FrozenSet<string> SupportedExtensions = FrozenSet.Create(
        StringComparer.OrdinalIgnoreCase,
        ".cs",
        ".csproj"
    );

    private static readonly IReadOnlyList<string> SupportedSearchPatterns = ["*.cs", "*.csproj"];

    // Matches the platform default file system case sensitivity: case-insensitive on Windows/macOS,
    // case-sensitive on Linux, so files whose names differ only by case are not collapsed into one.
    private static readonly StringComparer PathComparer =
        OperatingSystem.IsWindows() || OperatingSystem.IsMacOS()
            ? StringComparer.OrdinalIgnoreCase
            : StringComparer.Ordinal;

    private readonly ICoconaAppContextAccessor _coconaAppContextAccessor;
    private readonly IDotNetBuild _dotNetBuild;
    private readonly IDotNetFilesDetector _dotNetFilesDetector;
    private readonly ILogger<Commands> _logger;
    private readonly IProjectXmlRewriter _projectXmlRewriter;
    private readonly IResharperSuppressionToSuppressMessage _resharperSuppressionToSuppressMessage;
    private readonly ISourceFileReformatter _sourceFileReformatter;
    private readonly ISourceFileSuppressionRemover _sourceFileSuppressionRemover;
    private readonly IXmlDocCommentRemover _xmlDocCommentRemover;

    [SuppressMessage(
        category: "FunFair.CodeAnalysis",
        checkId: "FFS0023: Use ILogger rather than ILogger<T>",
        Justification = "Needed in this case"
    )]
    public Commands(
        IProjectXmlRewriter projectXmlRewriter,
        ISourceFileReformatter sourceFileReformatter,
        IXmlDocCommentRemover xmlDocCommentRemover,
        IResharperSuppressionToSuppressMessage resharperSuppressionToSuppressMessage,
        ISourceFileSuppressionRemover sourceFileSuppressionRemover,
        IDotNetBuild dotNetBuild,
        IDotNetFilesDetector dotNetFilesDetector,
        ICoconaAppContextAccessor coconaAppContextAccessor,
        ILogger<Commands> logger
    )
    {
        this._projectXmlRewriter = projectXmlRewriter;
        this._sourceFileReformatter = sourceFileReformatter;
        this._xmlDocCommentRemover = xmlDocCommentRemover;
        this._resharperSuppressionToSuppressMessage = resharperSuppressionToSuppressMessage;
        this._sourceFileSuppressionRemover = sourceFileSuppressionRemover;
        this._dotNetBuild = dotNetBuild;
        this._dotNetFilesDetector = dotNetFilesDetector;
        this._coconaAppContextAccessor = coconaAppContextAccessor;
        this._logger = logger;
    }

    // ! Current is always set once Cocona has started invoking a command
    private CancellationToken CurrentCancellationToken => this._coconaAppContextAccessor.Current!.CancellationToken;

    [Command(Description = "Format C# source files and project files")]
    [OptionLikeCommand("self-test", [], typeof(SelfTestCommand), nameof(SelfTestCommand.SelfTest))]
    [SuppressMessage(
        category: "Meziantou.Analyzer",
        checkId: "MA0109: Consider adding an overload with a Span<T> or Memory<T>",
        Justification = "string[] is required for Cocona to bind CLI positional arguments"
    )]
    public async Task<int> CleanupAsync(
        [Argument(Description = "Files, globs, or folders to process")] string[] inputs,
        [Option(
            name: "remove-suppressions",
            Description = "Remove redundant [SuppressMessage] attributes (requires --build-root)"
        )]
            bool removeSuppressions = false,
        [Option(
            name: "build-root",
            Description = "Root directory used for dotnet build when --remove-suppressions is enabled"
        )]
            string? buildRoot = null
    )
    {
        if (removeSuppressions && string.IsNullOrWhiteSpace(buildRoot))
        {
            this._logger.LogBuildRootRequired();

            return Constants.ExitCodes.Error;
        }

        if (!string.IsNullOrWhiteSpace(buildRoot) && !Directory.Exists(buildRoot))
        {
            this._logger.LogBuildRootNotFound(buildRoot);

            return Constants.ExitCodes.Error;
        }

        (IReadOnlyList<string> resolvedFiles, IReadOnlyList<string> missingFiles) = ResolveInputs(inputs);

        if (missingFiles.Count != 0)
        {
            this.LogMissingFiles(missingFiles);

            return Constants.ExitCodes.Error;
        }

        if (resolvedFiles is [])
        {
            this._logger.LogNoInputFiles();

            return Constants.ExitCodes.Error;
        }

        if (!this.ValidateFileTypes(resolvedFiles))
        {
            return Constants.ExitCodes.Error;
        }

        try
        {
            BuildContext? buildContext = await this.BuildContextOrNullAsync(
                removeSuppressions: removeSuppressions,
                buildRoot: buildRoot
            );

            (int updatedCount, bool hadFailures) = await this.ProcessAllFilesAsync(
                resolvedFiles: resolvedFiles,
                buildContext: buildContext
            );

            this._logger.LogCompleted(fileCount: resolvedFiles.Count, updatedCount: updatedCount);

            return hadFailures ? Constants.ExitCodes.Error : Constants.ExitCodes.Success;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            this._logger.LogCommandFailed(exception.Message, exception: exception);

            return Constants.ExitCodes.Error;
        }
    }

    private void LogMissingFiles(IReadOnlyList<string> missingFiles)
    {
        foreach (string missingFile in missingFiles)
        {
            this._logger.LogFileNotFound(missingFile);
        }
    }

    private async Task<(int UpdatedCount, bool HadFailures)> ProcessAllFilesAsync(
        IReadOnlyList<string> resolvedFiles,
        BuildContext? buildContext
    )
    {
        int updatedCount = 0;
        int failureCount = 0;

        // Parallelise when no build context; with one, suppression removal requires a serial dotnet build per file
        int maxDegree = buildContext is null ? Environment.ProcessorCount : 1;

        await Parallel.ForEachAsync(
            source: resolvedFiles,
            parallelOptions: new()
            {
                MaxDegreeOfParallelism = maxDegree,
                CancellationToken = this.CurrentCancellationToken,
            },
            body: async (file, _) =>
            {
                this._logger.LogProcessingFile(file);

                try
                {
                    bool updated = await this.ProcessFileAsync(filePath: file, buildContext: buildContext);

                    if (updated)
                    {
                        Interlocked.Increment(ref updatedCount);
                        this._logger.LogFileUpdated(file);
                    }
                    else
                    {
                        this._logger.LogFileUnchanged(file);
                    }
                }
                catch (Exception exception) when (exception is not OperationCanceledException)
                {
                    Interlocked.Increment(ref failureCount);
                    this._logger.LogFileProcessingFailed(
                        fileName: file,
                        message: exception.Message,
                        exception: exception
                    );
                }
            }
        );

        return (updatedCount, failureCount != 0);
    }

    private async ValueTask<BuildContext?> BuildContextOrNullAsync(bool removeSuppressions, string? buildRoot)
    {
        if (!removeSuppressions || buildRoot is null)
        {
            return null;
        }

        DotNetFiles dotNetFiles = await this._dotNetFilesDetector.FindAsync(
            baseFolder: buildRoot,
            cancellationToken: this.CurrentCancellationToken
        );

        BuildSettings buildSettings = await this._dotNetBuild.LoadBuildSettingsAsync(
            projects: dotNetFiles.Projects,
            cancellationToken: this.CurrentCancellationToken
        );

        return new BuildContext(
            SourceDirectory: buildRoot,
            BuildSettings: buildSettings,
            BuildOverride: new BuildOverride(PreRelease: true)
        );
    }

    private async ValueTask<bool> ProcessFileAsync(string filePath, BuildContext? buildContext)
    {
        string extension = Path.GetExtension(filePath);

        if (StringComparer.OrdinalIgnoreCase.Equals(x: extension, y: ".cs"))
        {
            return await this.ProcessCSharpFileAsync(filePath: filePath, buildContext: buildContext);
        }

        if (StringComparer.OrdinalIgnoreCase.Equals(x: extension, y: ".csproj"))
        {
            return await this.ProcessProjectFileAsync(filePath);
        }

        return false;
    }

    private async ValueTask<bool> ProcessCSharpFileAsync(string filePath, BuildContext? buildContext)
    {
        string original = await File.ReadAllTextAsync(
            path: filePath,
            encoding: TextEncoding.Utf8NoBom,
            cancellationToken: this.CurrentCancellationToken
        );

        string content = original;
        content = this._resharperSuppressionToSuppressMessage.Replace(content);
        content = this._xmlDocCommentRemover.RemoveXmlDocComments(content);
        content = await this._sourceFileReformatter.ReformatAsync(
            fileName: filePath,
            content: content,
            cancellationToken: this.CurrentCancellationToken
        );
        content = LineEndings.MatchOriginal(original: original, updated: content);

        if (buildContext is { } ctx)
        {
            content = await this._sourceFileSuppressionRemover.RemoveSuppressionsAsync(
                fileName: filePath,
                content: content,
                buildContext: ctx,
                cancellationToken: this.CurrentCancellationToken
            );
        }

        if (StringComparer.Ordinal.Equals(x: original, y: content))
        {
            return false;
        }

        if (
            RoslynSyntaxValidation.CountSyntaxErrors(content: content, cancellationToken: this.CurrentCancellationToken)
            > RoslynSyntaxValidation.CountSyntaxErrors(
                content: original,
                cancellationToken: this.CurrentCancellationToken
            )
        )
        {
            this._logger.LogUnparseableResultNotWritten(filePath);

            return false;
        }

        await File.WriteAllTextAsync(
            path: filePath,
            contents: content,
            encoding: TextEncoding.Utf8NoBom,
            cancellationToken: this.CurrentCancellationToken
        );

        return true;
    }

    private async ValueTask<bool> ProcessProjectFileAsync(string filePath)
    {
        string original = await File.ReadAllTextAsync(
            path: filePath,
            encoding: TextEncoding.Utf8NoBom,
            cancellationToken: this.CurrentCancellationToken
        );

        XmlDocument doc = new();
        doc.LoadXml(original);

        bool changed = this._projectXmlRewriter.NormaliseReferenceMetadata(projectDocument: doc, filename: filePath);

        changed |= this._projectXmlRewriter.ReOrderPropertyGroups(projectDocument: doc, filename: filePath);

        changed |= this._projectXmlRewriter.ReOrderIncludes(projectDocument: doc, filename: filePath);

        if (!changed)
        {
            return false;
        }

        string rewritten = LineEndings.MatchOriginal(
            original: original,
            updated: await ProjectXmlSerializer.ToProjectFileTextAsync(
                document: doc,
                cancellationToken: this.CurrentCancellationToken
            )
        );

        if (StringComparer.Ordinal.Equals(x: original, y: rewritten))
        {
            return false;
        }

        await ProjectXmlSerializer.WriteAsync(
            filePath: filePath,
            content: rewritten,
            cancellationToken: this.CurrentCancellationToken
        );

        return true;
    }

    private bool ValidateFileTypes(IReadOnlyList<string> files)
    {
        bool valid = true;

        foreach (string file in files)
        {
            string extension = Path.GetExtension(file);

            if (!SupportedExtensions.Contains(extension))
            {
                this._logger.LogInvalidFileType(file);
                valid = false;
            }
        }

        return valid;
    }

    private static (IReadOnlyList<string> Files, IReadOnlyList<string> MissingFiles) ResolveInputs(
        IEnumerable<string> inputs
    )
    {
        string currentDirectory = Directory.GetCurrentDirectory();
        List<string> resolved = [];
        List<string> missing = [];

        foreach (string input in inputs)
        {
            if (Directory.Exists(input))
            {
                resolved.AddRange(ScanDirectory(input));
            }
            else if (ContainsWildcard(input))
            {
                resolved.AddRange(ExpandGlob(glob: input, currentDirectory: currentDirectory));
            }
            else if (File.Exists(input))
            {
                resolved.Add(input);
            }
            else
            {
                missing.Add(input);
            }
        }

        if (missing.Count != 0)
        {
            return ([], missing);
        }

        IReadOnlyList<string> files = [.. resolved.Distinct(PathComparer).Order(PathComparer)];

        return (files, []);
    }

    private static IEnumerable<string> ScanDirectory(string directory)
    {
        return SourceTree
            .EnumerateFiles(directory: directory, searchPatterns: SupportedSearchPatterns)
            .Where(file =>
                GeneratedSource.IsNonGenerated(
                    Path.DirectorySeparatorChar + Path.GetRelativePath(relativeTo: directory, path: file)
                )
            );
    }

    public static IEnumerable<string> ExpandGlob(string glob, string currentDirectory)
    {
        (string baseDirectory, string pattern) = GetGlobBaseDirectoryAndPattern(
            glob: glob,
            currentDirectory: currentDirectory
        );

        Matcher matcher = new();
        matcher.AddInclude(pattern);

        return matcher
            .GetResultsInFullPath(baseDirectory)
            .Where(file =>
                GeneratedSource.IsNonGenerated(
                    Path.DirectorySeparatorChar + Path.GetRelativePath(relativeTo: baseDirectory, path: file)
                )
            );
    }

    private static (string BaseDirectory, string Pattern) GetGlobBaseDirectoryAndPattern(
        string glob,
        string currentDirectory
    )
    {
        int firstWildcard = glob.IndexOfAny(['*', '?']);
        int lastSeparator =
            firstWildcard < 0
                ? -1
                : glob[..firstWildcard].LastIndexOfAny([Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar]);

        if (lastSeparator < 0)
        {
            return (currentDirectory, glob);
        }

        string baseDirectory = Path.GetFullPath(glob[..lastSeparator], currentDirectory);
        string pattern = glob[lastSeparator..].TrimStart(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        return (baseDirectory, pattern);
    }

    private static bool ContainsWildcard(string input)
    {
        return input.Contains(value: '*', comparisonType: StringComparison.Ordinal)
            || input.Contains(value: '?', comparisonType: StringComparison.Ordinal);
    }
}
