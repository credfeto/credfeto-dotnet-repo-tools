using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Credfeto.DotNet.Repo.Tools.Build.Interfaces;
using Credfeto.DotNet.Repo.Tools.Models;
using Credfeto.DotNet.Repo.Tools.Models.Packages;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Models;
using Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services.LoggingExtensions;
using Microsoft.Extensions.Logging;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Services;

public sealed class DependaBotConfigBuilder : IDependaBotConfigBuilder
{
    private const string Reviewer = "credfeto";
    private const string RootDirectory = "/";

    // Sort order: unscoped packages first, then scoped packages, each alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> BabelPatterns = ["babel-*", "@babel/*"];

    // Sort order: unscoped packages first, then scoped packages, each alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> EslintPatterns =
    [
        "eslint",
        "eslint-plugin-*",
        "globals",
        "typescript-eslint",
        "@eslint/*",
        "@typescript-eslint/*",
    ];

    // Sort order: unscoped packages first, then scoped packages, each alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> ReactPatterns =
    [
        "react",
        "react-dom",
        "@testing-library/*",
        "@types/react",
        "@types/react-dom",
        "@vitejs/plugin-react",
    ];

    // Sort order: unscoped packages first, then scoped packages, each alphabetical, ascending, case-insensitive
    private static readonly IReadOnlyList<string> VitestPatterns = ["vitest", "@vitest/*"];

    // Sort order: alphabetical by group name, ascending, case-insensitive (no pattern is shared between groups, so Dependabot's first-match rule is unaffected)
    private static readonly IReadOnlyList<DependabotGroup> NpmGroups =
    [
        new(Name: "babel", AppliesTo: "version-updates", Patterns: BabelPatterns),
        new(Name: "babel-security", AppliesTo: "security-updates", Patterns: BabelPatterns),
        new(Name: "eslint", AppliesTo: "version-updates", Patterns: EslintPatterns),
        new(Name: "eslint-security", AppliesTo: "security-updates", Patterns: EslintPatterns),
        new(Name: "react", AppliesTo: "version-updates", Patterns: ReactPatterns),
        new(Name: "react-security", AppliesTo: "security-updates", Patterns: ReactPatterns),
        new(Name: "vitest", AppliesTo: "version-updates", Patterns: VitestPatterns),
        new(Name: "vitest-security", AppliesTo: "security-updates", Patterns: VitestPatterns),
    ];

    private readonly ILogger<DependaBotConfigBuilder> _logger;

    public DependaBotConfigBuilder(ILogger<DependaBotConfigBuilder> logger)
    {
        this._logger = logger;
    }

    public ValueTask<string> BuildDependabotConfigAsync(
        RepoContext repoContext,
        string templateFolder,
        DotNetFiles dotNetFiles,
        IReadOnlyList<PackageUpdate> packages,
        CancellationToken cancellationToken
    )
    {
        List<string> config = DependabotConfigWriter.StartConfig();

        if (repoContext.HasSubModules())
        {
            this.AddEcosystemSection(
                config: config,
                ecoSystem: "gitsubmodule",
                packageTypeLabel: CommonLabels.SubModule,
                directory: RootDirectory
            );
        }

        if (dotNetFiles.HasSolutionsAndProjects)
        {
            this.AddNuGetSections(config: config, repoContext: repoContext, packages: packages);
        }

        if (repoContext.HasNpmAndYarn(out IReadOnlyList<string>? npmDirectories))
        {
            foreach (string dir in npmDirectories)
            {
                this.AddNpmSection(config: config, directory: dir);
            }
        }

        if (repoContext.HasDockerFiles(out IReadOnlyList<string>? dockerDirectories))
        {
            this.AddEcosystemSections(
                config: config,
                ecoSystem: "docker",
                packageTypeLabel: CommonLabels.Docker,
                directories: dockerDirectories
            );
        }

        if (repoContext.HasNonStandardGithubActions(templateFolder))
        {
            this.AddEcosystemSection(
                config: config,
                ecoSystem: "github-actions",
                packageTypeLabel: CommonLabels.GitHubActions,
                directory: RootDirectory
            );
        }

        if (repoContext.HasPython(out IReadOnlyList<string>? pythonDirectories))
        {
            this.AddEcosystemSections(
                config: config,
                ecoSystem: "pip",
                packageTypeLabel: CommonLabels.Python,
                directories: pythonDirectories
            );
        }

        return ValueTask.FromResult(DependabotConfigWriter.ToDocument(config));
    }

    private void AddEcosystemSections(
        List<string> config,
        string ecoSystem,
        string packageTypeLabel,
        IReadOnlyList<string> directories
    )
    {
        foreach (string directory in directories)
        {
            this.AddEcosystemSection(
                config: config,
                ecoSystem: ecoSystem,
                packageTypeLabel: packageTypeLabel,
                directory: directory
            );
        }
    }

    private void AddEcosystemSection(List<string> config, string ecoSystem, string packageTypeLabel, string directory)
    {
        this._logger.LogAddingConfigForEcosystem(ecoSystem: ecoSystem, directory: directory);

        DependabotConfigWriter.AddEcosystemSection(
            config: config,
            ecoSystem: ecoSystem,
            directory: directory,
            packageTypeLabel: packageTypeLabel,
            reviewer: Reviewer
        );
    }

    private void AddNuGetSections(
        List<string> config,
        in RepoContext repoContext,
        IReadOnlyList<PackageUpdate> packages
    )
    {
        // Sort order: as returned by HasGlobalJson, or the root directory alone when there is no global.json
        IReadOnlyList<string> directories = repoContext.HasGlobalJson(out IReadOnlyList<string>? globalJsonDirectories)
            ? globalJsonDirectories
            : [RootDirectory];

        foreach (string directory in directories)
        {
            this.AddNuGetSection(config: config, directory: directory, packages: packages);
        }
    }

    private void AddNuGetSection(List<string> config, string directory, IReadOnlyList<PackageUpdate> packages)
    {
        this._logger.LogAddingConfigForEcosystem(ecoSystem: "nuget", directory: directory);

        DependabotConfigWriter.AddNuGetSection(
            config: config,
            directory: directory,
            packageTypeLabel: CommonLabels.DotNet,
            reviewer: Reviewer,
            packages: packages
        );
    }

    private void AddNpmSection(List<string> config, string directory)
    {
        this._logger.LogAddingConfigForEcosystem(ecoSystem: "npm", directory: directory);

        DependabotConfigWriter.AddNpmSection(
            config: config,
            directory: directory,
            packageTypeLabel: CommonLabels.Npm,
            reviewer: Reviewer,
            groups: NpmGroups
        );
    }
}
