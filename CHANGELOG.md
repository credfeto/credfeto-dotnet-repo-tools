# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

<!--
Please ADD ALL Changes to the UNRELEASED SECTION and not a specific release
-->

## [Unreleased]
### Security
### Added
### Fixed
- Use EnableConfigurationBindingGenerator instead of the obsolete Binder property in rewriter
### Changed
### Deprecated
### Removed
### Deployment Changes

<!--
Releases that have at least been deployed to staging, BUT NOT necessarily released to live.  Changes should be moved from [Unreleased] into here as they are merged into the appropriate release branch
-->

## [1.5.54] - 2027-01-02
### Added
- README note on the glibc version the native Linux tools need
### Fixed
- A ReSharper comment on a statement in a lambda is no longer turned into a bad attribute
- A project whose label name matches another label no longer creates a duplicate label
- updaterepo's publish check uses each project's own trimming setting, so native AOT projects pass
- updaterepo no longer skips repositories for not referencing SecurityCodeScan.VS2019 and SourceLink
- Generated project labels stay within GitHub's 50 character name and 100 character description limits
- Generated labeler file is valid YAML when a project name contains an apostrophe
### Changed
- The docker label also matches compose.yml, compose.yaml and docker-compose.yaml files
- The github-actions label matches workflow and composite action files ending in .yml or .yaml
- Generated labeler.yml uses the actions/labeler v5+ format, which the old format did not match
- cscleanup and updaterepo use System.CommandLine; long option names are case-sensitive
- A single-value option given twice is an error; an unknown option exits 1 (cscleanup was 129)
- updaterepo rejects arguments after --
- cscleanup and updaterepo are published trimmed and as native AOT for linux-x64
- Other platforms get a framework-dependent package
- Dependencies - Updated CSharpier.Core to 1.4.3
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.13.0
- Dependencies - Updated NuGet.Protocol to 8.0.1
- Dependencies - Updated Newtonsoft.Json to 13.0.4
- Dependencies - Updated System.Security.Cryptography.Pkcs to 11.0.1
- Generated labels now include the submodule label used by Dependabot git submodule updates
- The dotnet label is renamed to DotNet in place, so existing issues and PRs keep the label
- cscleanup needs -- before file names that start with -, such as -old.cs
- Dependencies - Updated FunFair.BuildCheck to 474.2.24.3142
### Removed
- SQL formatting is removed from cscleanup

## [1.5.53] - 2026-12-13
### Added
- Integration tests for DotNetBuild and DotNetSolutionCheck in a new test project (#278)
### Fixed
- Dependabot nuget section points at each folder holding global.json, so the pinned SDK is used (#427)
- Repository scans skip build, dependency and hidden folders, matched case-insensitively (#429)
- Values written to dependabot and labels YAML are escaped as YAML double-quoted scalars (#430)
- Dependabot docker and pip sections are generated per folder holding the file (#450)
### Changed
- Git and dotnet are run from resolved absolute paths, so PATH lookups cannot redirect them (#274)
- Dependencies - Updated FunFair.BuildVersion to 6.2.21.2636
- Labeler and labels configuration updated for the new integration tests project (#278)
- Updated Blocked label colour and description in generated labels config
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.2.174.2765
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.180.2416
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.157.2035
- Dependencies - Updated FunFair.Test.Common and FunFair.Test.Source.Generator to 6.4.8.3147
- Dependencies - Updated Meziantou.Analyzer to 3.0.354

## [1.5.52] - 2026-12-11
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.222.3169
- Dependencies - Updated FunFair.BuildCheck to 474.2.23.3058
- Dependencies - Updated FunFair.BuildVersion to 6.2.20.2615
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.33.2891
- Dependencies - Updated Meziantou.Analyzer to 3.0.353

## [1.5.51] - 2026-12-10
### Added
- Dependabot config: group eslint, react and babel npm updates and add generated-by header
### Fixed
- Missing template source files are now logged as a warning and no longer reported as up to date
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.156.2005
- Dependencies - Updated Meziantou.Analyzer to 3.0.350
- HTTPS clones now use the external git path so they honour cancellation (#223)

## [1.5.50] - 2026-12-10
### Fixed
- Generated dependabot, labels and partial files always use LF line endings - #246
### Changed
- Git.Tests build test repositories in-process via LibGit2Sharp (about 2x faster) - #411
- CleanUp benchmark tests use a short smoke run (1 warmup, 3 iterations) - #411
- Dependencies - Updated Credfeto.Enumeration to 1.2.173.2738
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.13.4
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.179.2387

## [1.5.49] - 2026-12-09
### Fixed
- Template sync now deletes files from mirror-folders that no longer exist in the template (#401)
### Changed
- SDK - Updated DotNet SDK to 11.0.101

## [1.5.48] - 2026-12-09
### Fixed
- Formatter glob inputs now exclude generated files like directory inputs do (#249)
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.172.2720
- Build - Target linux-x64 only for runtime identifiers (#417)
- Dependencies - Updated Meziantou.Analyzer to 3.0.346
- Dependencies - Updated Microsoft.Extensions to 11.1.0
- Dependencies - Updated NuGet to 8.0.1

## [1.5.47] - 2026-12-07
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.155.1981
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.178.2363

## [1.5.46] - 2026-12-05
### Changed
- Dependencies - Updated xunit.analyzers to 2.4.0
- Dependencies - Updated xunit.v3 to 4.0.4
- Dependencies - Updated Credfeto.Enumeration to 1.2.171.2685
- Dependencies - Updated Serilog.Extensions.Logging to 11.0.1
- Dependencies - Updated Serilog.Sinks.Console to 6.1.2

## [1.5.45] - 2026-12-04
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.154.1946
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.177.2328

## [1.5.44] - 2026-12-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.170.2667
- Dependencies - Updated SonarAnalyzer.CSharp to 10.38.0.16364

## [1.5.43] - 2026-12-02
### Fixed
- Bulk updaters now persist package and tracking caches when cancelled (#247)
- Each cache save is isolated so one failing save does not stop the others (#247)
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.176.2313
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.153.1931

## [1.5.42] - 2026-12-02
### Changed
- Dependencies - Updated Meziantou.Analyzer to 3.0.344
- Dependencies - Updated Credfeto.Enumeration to 1.2.169.2661

## [1.5.41] - 2026-12-01
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.152.1921
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.175.2303

## [1.5.40] - 2026-11-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.168.2647
- Dependencies - Updated Meziantou.Analyzer to 3.0.343

## [1.5.39] - 2026-11-29
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.151.1912
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.174.2294

## [1.5.38] - 2026-11-28
### Changed
- Dependencies - Updated CSharpier to 1.4.2

## [1.5.37] - 2026-11-28
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.221.3058
- Dependencies - Updated Credfeto.Enumeration to 1.2.167.2641

## [1.5.36] - 2026-11-27
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.150.1907
- Dependencies - Updated Credfeto.ChangeLog to 1.10.220.3050
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.173.2289

## [1.5.35] - 2026-11-27
### Fixed
- Template update removes cleanup.files entries first for every repository and logs each one (#360)
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.166.2629

## [1.5.34] - 2026-11-25
### Changed
- updaterepo uses a custom command-line runner instead of Cocona, adds --self-test, ships ReadyToRun
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.172.2273
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.149.1891

## [1.5.33] - 2026-11-25
### Fixed
- Bulk cleanup and formatter compare content/paths case-sensitively, so case-only changes are kept
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.165.2617

## [1.5.32] - 2026-11-24
### Fixed
- SDK and package updates no longer edit CHANGELOG.md for *-template repositories (issue #351)
- Template updater now updates src/global.json in repositories without a .NET solution (#395)

## [1.5.31] - 2026-11-23
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.219.3001
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.148.1882
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.171.2264

## [1.5.30] - 2026-11-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.164.2610
- Dependencies - Updated Meziantou.Analyzer to 3.0.342

## [1.5.29] - 2026-11-22
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.32.2718
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.147.1876
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.170.2258

## [1.5.28] - 2026-11-21
### Changed
- Dependencies - Updated CSharpier to 1.4.1
- Dependencies - Updated Credfeto.Enumeration to 1.2.163.2606
- Dependencies - Updated Microsoft.Extensions to 11.0.1

## [1.5.27] - 2026-11-20
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.146.1868
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.31.2712
- Dependencies - Updated SonarAnalyzer.CSharp to 10.37.0.15768
- Dependencies - Updated Credfeto.ChangeLog to 1.10.218.2987
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.169.2250

## [1.5.26] - 2026-11-20
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.162.2599

## [1.5.25] - 2026-11-20
### Fixed
- Dependency reducer: recompute allPackageIds after each removal so guard packages are released
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.30.2708
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.168.2245
- cscleanup is published as self-contained ReadyToRun for linux-x64/linux-arm64 only, not native AOT
- cscleanup runs with InvariantGlobalization, and its package includes readme and project URL metadata
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.145.1863
- Formatter and cleanup scans skip .git, bin and obj folders, so build-output copies aren't processed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.217.2983

## [1.5.24] - 2026-11-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.161.2590
- Dependencies - Updated Serilog.Extensions.Logging to 11.0.0
- Moved from deprecated Microsoft.Extensions.Http.Polly to Microsoft.Extensions.Http.Resilience
- Internal library projects are no longer packable; only updaterepo and cscleanup are published
- (build) Removed the transitive Microsoft.Gen.Logging analyzer clashing with the logging generator

## [1.5.23] - 2026-11-18
### Added
- Added a --self-test switch to cscleanup that proves the tool can start without doing any work
### Fixed
- check-dependencies now commits each successful dependency removal (#322)
- DependencyReducer source scans now ignore obj/ and bin/ folders (#252)
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.29.2704
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.144.1853
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.167.2236
- BulkCodeCleanUp design comment now describes actual behaviour (#321)
- Dependencies - Updated FunFair.BuildCheck to 474.2.22.2985

## [1.5.22] - 2026-11-16
### Fixed
- Mirror folders are now copied correctly when the work folder is passed as a relative path (#235)
- Refresh the remote's HEAD before resolving the default branch to detect renamed defaults (#222)
- cscleanup (Repo.Formatter) runs NormaliseReferenceMetadata on .csproj, matching code-cleanup (#324)
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.166.2220
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.143.1843
- Dependencies - Updated Meziantou.Analyzer to 3.0.341
- Dependabot YAML writing consolidated in DependabotConfigWriter (was DependabotGroupWriter) (#331)
- Dependencies - Updated Credfeto.Enumeration to 1.2.160.2579
- Removed the unused global.json rollForward setting from DotNetVersionSettings (#323)
### Removed
- The unused global.json rollForward setting is no longer read (#323)

## [1.5.21] - 2026-11-15
### Fixed
- Package updates use SemVer-aware comparison, so a stable release isn't replaced by its prerelease
### Changed
- Dependencies - Updated CSharpier to 1.4.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.36.0.15337
- Dependencies - Updated xunit.analyzers to 2.3.0
- Dependencies - Updated xunit.v3 to 4.0.3
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.165.2159
- Dependencies - Updated Microsoft.Extensions to 11.0.0
- Dependencies - Updated NuGet to 8.0.0
- Target .NET 11 (SDK 11.0.100-rc.3.26522.148) and enable runtime-async
- Dependencies - Updated Meziantou.Analyzer to 3.0.340
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 2.2.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.159.2554
- Dependencies - Updated Credfeto.ChangeLog to 1.10.216.2909
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.28.2699

## [1.5.20] - 2026-11-13
### Fixed
- TrackingItemsConverter rejects bad tracking.json so TrackingCache recovers, not crashes (#218)
- dotnet build, test and publish pass arguments individually, so paths with spaces aren't split (#254)
- Bulk tools now write the tracking content hash instead of raw HeadRev to the tracking cache (#299)
- cscleanup and code-cleanup keep each file's existing line endings (CRLF or LF) on format (#374)
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.164.2139
- Dependency reducer reuses one repo-level XML cache per run instead of one per project (#253)
- code-cleanup: removed unused required --packages option
- Dependencies - Updated Meziantou.Analyzer to 3.0.320
- Dependencies - Updated Credfeto.ChangeLog to 1.10.211.2823
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.142.1766
- Dependencies - Updated Credfeto.Enumeration to 1.2.158.2511
- SDK - Updated DotNet SDK to 11.0.100-rc.3.26522.148
### Removed
- code-cleanup no longer requires or loads the unused --release config file (#320)

## [1.5.19] - 2026-10-31
### Fixed
- Formatter glob patterns without a directory prefix (e.g. "Foo*.cs") now match the current directory
- Generated dependabot npm section emits a valid directory (e.g. "/") for a root package.json
- Tracking hash generator excludes generated obj/bin/.git files, so no-change detection is reliable
- GitRepositoryFactory re-clones when the working directory isn't a valid git repository (#219)
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.19.0
- Dependencies - Updated FunFair.Test to 6.4.7.2960
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.7.2960
- Dependencies - Updated Microsoft.Extensions to 10.0.14
- Dependencies - Updated Credfeto.Enumeration to 1.2.156.2472
- Dependencies - Updated Meziantou.Analyzer to 3.0.318

## [1.5.18] - 2026-10-29
### Added
- Generated Dependabot config groups vitest and @vitest/* updates into one PR per npm/yarn directory
### Changed
- Replaced em dash characters with plain punctuation across this repo's docs, code, tests and labels
- The never-close label description now uses a semicolon instead of an em dash
- Resynced the label descriptions in docs/github-labels.md to match the generated labels
- Dependencies - Updated Nullable.Extended.Analyzer to 1.17.1
- Dependencies - Updated FunFair.BuildCheck to 474.2.21.2862
- SDK - Updated DotNet SDK to 10.0.403
- Dependencies - Updated Meziantou.Analyzer to 3.0.317

## [1.5.17] - 2026-10-22
### Fixed
- Formatter glob patterns without a directory prefix (e.g. "Foo*.cs") now match the current directory
- Generated dependabot npm section emits a valid directory (e.g. "/") for a root package.json
- Credfeto.DotNet.Repo.Tools.Cmd and Credfeto.DotNet.Repo.Formatter no longer hang on exit on Linux
### Changed
- Rewrote README.md, documented missing commands and options, and moved reference material into docs/
- Dependencies - Updated SonarAnalyzer.CSharp to 10.35.0.4138
- Dependencies - Updated Roslynator.Analyzers to 5.0.1
- Dependencies - Updated xunit.analyzers to 2.2.0
- Dependencies - Updated xunit.v3 to 4.0.2
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 18.12.1
- Dependencies - Updated FunFair.BuildCheck to 474.2.19.2787
- SDK - Updated DotNet SDK to 10.0.402
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.20.2501
- Dependencies - Updated Credfeto.ChangeLog to 1.10.208.2725
- Dependencies - Updated Microsoft.Extensions to 10.0.13
- Dependencies - Updated Nullable.Extended.Analyzer to 1.17.0

## [1.5.16] - 2026-09-26
### Fixed
- Formatter cleanup no longer aborts the batch when one file fails; missing inputs reported upfront
- Cleanup: redundant SuppressMessage removal now detects attributes wrapped across multiple lines
- XML doc comments are now actually removed by cscleanup and the bulk clean-up
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.13
- Dependencies - Updated Meziantou.Analyzer to 3.0.284

## [1.5.15] - 2026-09-20
### Fixed
- SDK selection no longer wrongly prefers a repo's prerelease SDK; rc builds now compare correctly
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.12
- Dependencies - Updated Meziantou.Analyzer to 3.0.264
- Dependencies - Updated FunFair.BuildCheck to 474.2.17.2723

## [1.5.14] - 2026-09-18
### Changed
- Dependencies - Updated FunFair.BuildCheck to 474.2.16.2711

## [1.5.13] - 2026-09-17
### Fixed
- Ctrl+C now cleanly cancels a bulk update-packages/formatter run
- One repository's failure no longer aborts or hangs a batch run; it's logged and the run continues
- Git operations that emit large amounts of diagnostic output no longer hang the tool
- Git operations no longer break when a path, branch name, or commit message has spaces or quotes

## [1.5.12] - 2026-09-16
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.206.2608
- Dependencies - Updated Meziantou.Analyzer to 3.0.259

## [1.5.11] - 2026-09-14
### Fixed
- Release generation - Pass the changelog language to ExtractReleaseNotesFromFileAsync
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.154.2267
- Dependencies - Updated Nullable.Extended.Analyzer to 1.16.6891
- Dependencies - Updated SonarAnalyzer.CSharp to 10.34.0.3385
- Dependencies - Updated Credfeto.ChangeLog to 1.10.205.2578
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.160.1934
- Dependencies - Updated FunFair.BuildCheck to 474.2.15.2688
- Dependencies - Updated FunFair.Test to 6.4.6.2749
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.6.2749
- Dependencies - Updated Microsoft.Extensions to 10.0.12
- Dependencies - Updated NuGet to 7.9.0
- Dependencies - Updated Meziantou.Analyzer to 3.0.257
- Dependencies - Updated xunit.analyzers to 2.1.0
- Dependencies - Updated xunit.v3 to 4.0.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.138.1557

## [1.5.10] - 2026-09-09
### Added
- Repo cleanup normalises child-element reference metadata (e.g. Version) into attribute form
### Fixed
- MSBuild --nowarn quoting on Linux corrupted the first and last suppressed warning code
- Git push, commit, branch and hard-reset commands now throw on a non-zero exit code
- Skip normalising reference child-element metadata to attributes when duplicate child elements exist
### Changed
- SDK - Updated DotNet SDK to 10.0.401

## [1.5.9] - 2026-09-05
### Fixed
- ReSharper comment-to-attribute conversion corrupting source when comment is inside a method body
- Added missing IncludeAssets and switched tests to xunit.v3.aot.mtp-v2, fixing build-pre-release
- Dependency reducer no longer skips re-analysis on clean/skipped repos or marks aborted runs complete
- IDE0022/IDE1006 analyzer errors that were breaking build-pre-release CI on main
- Consumer code migrated to Credfeto.ChangeLog 1.10.200.2469's DI-based service APIs
- MA0002 analyzer errors from the Meziantou.Analyzer 3.0.177 bump, breaking build-pre-release CI
- Tracking no longer compares a content hash with a commit SHA, so bulk runs stop rebuilding all
- Release generation no longer hangs when the incremented release branch already exists
- Publish framework selection compares versions numerically, so net10.0 is preferred over net9.0
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.152.2216
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.136.1515
- Dependencies - Updated CSharpIsNullAnalyzer to 0.2.19
- Dependencies - Updated Microsoft.CodeAnalysis.CSharp to 5.9.0
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.5
- Dependencies - Updated Roslynator.Analyzers to 5.0.0
- Dependencies - Updated SonarAnalyzer.CSharp to 10.33.0.1635
- Dependencies - Updated xunit.analyzers to 2.0.0
- Dependencies - Updated xunit.v3 to 4.0.0
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.159.1917
- Dependencies - Updated FunFair.BuildCheck to 474.2.11.2561
- Dependencies - Updated FunFair.BuildVersion to 6.2.19.2266
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.0.2617
- Dependencies - Updated Microsoft.Extensions to 10.0.11
- Dependencies - Updated FunFair.Test to 6.4.0.2617
- Dependencies - Updated Credfeto.ChangeLog to 1.10.200.2469
- Dependencies - Updated Meziantou.Analyzer to 3.0.177
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.13.2323
- Dependencies - Updated LibGit2Sharp to 0.32.0

## [1.5.8] - 2026-08-20
### Added
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Build
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Extensions
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Models
### Fixed
- CLI tools now return the correct process exit code on command errors instead of always exiting 0
- dependabot.yml is now created on the first run for a newly onboarded repository
- Standardise UTF-8 encoding (no BOM) across cleanup writes so reverted files stay byte-identical
- GitRepository.Active caches the opened LibGit2Sharp repository instead of leaking one per access
- PropertyGroup reordering/merging no longer breaks MSBuild property evaluation order
### Changed
- SDK - Updated DotNet SDK to 10.0.400

## [1.5.7] - 2026-07-19
### Added
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Formatter
### Fixed
- Fixed HasNonStandardGithubActions comparing a repo's workflows directory against itself
- Ensured csproj files written by CleanUp, Formatter and Dependency reduction end with one newline
### Changed
- SDK - Updated DotNet SDK to 10.0.302
- Dropped support for net9.0; all projects now target net10.0 only
- Updated NuGet package dependencies and fixed resulting build breakages

## [1.5.6] - 2026-07-11
### Fixed
- Removed the stray blank line after `updates:` in generated dependabot.yml, which failed yamllint

## [1.5.5] - 2026-07-10
### Fixed
- Generate .github/dependabot.yml with a trailing newline so end-of-file-fixer no longer rewrites it

## [1.5.4] - 2026-07-10
### Added
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Dependencies
### Fixed
- Also check for .razor files when determining if project needs Microsoft.NET.Sdk.Razor SDK
- Removed InternalsVisibleTo usage (banned by FFS0051) by making test-exercised internal types public
- Made GitCommandLine and GitRepository public in Credfeto.DotNet.Repo.Tools.Git
- Generate .github/dependabot.yml with yamllint-conforming YAML
### Changed
- Updated FunFair.CodeAnalysis to 7.2.6.2145 across all projects

## [1.5.3] - 2026-06-22
### Added
- Add unit tests for 100% code coverage: Credfeto.DotNet.Repo.Tools.Git
### Fixed
- Corrupt tracking.json no longer causes fatal exit - it is now treated as empty

## [1.5.2] - 2026-06-16
### Added
- Tests for Credfeto.DotNet.Repo.Tools.Release.Interfaces to achieve 100% code coverage
- Unit tests for Credfeto.DotNet.Repo.Tools.TemplateUpdate assembly to achieve 100% code coverage
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.DotNet assembly
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Packages
- Added unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Packages.Interfaces
- Unit tests for Credfeto.DotNet.Repo.Tools.CleanUp assembly to achieve 100% code coverage
### Fixed
- Fix LabelsBuilder generating yamllint-invalid labeler.yml and labels.yml
- Skip GitRepositoryFactoryTests.CanCloneHttpsAsync in environments without GitHub network access
### Changed
- SDK - Updated DotNet SDK to 10.0.301
- Add YAML comments to labeler.yml and labels.yml explaining their purpose and that they're generated
- Move labeler.yml and labels.yml document header and trailing newline handling into the builder

## [1.5.1] - 2026-06-04
### Added
- Add 'never-close' label type to repo configuration
- Unit tests for Credfeto.DotNet.Repo.Tools.Cmd covering all command methods with full coverage
- Added Blocked and Refactor labels to LabelsBuilder with appropriate colours and descriptions
- Unit tests for Credfeto.DotNet.Repo.Tracking with 100% code coverage
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Release
### Fixed
- Fixed spurious GitRepositoryLockedException caused by git background maintenance lock files
- Removed erroneous dollar sign from path glob pattern in LabelsBuilder
### Changed
- Converted standalone benchmarks to a test project using FunFair.Test.Common LoggingTestBase

## [1.5.0] - 2026-05-11
### Added
- Add Bug, Enhancement, Performance and Security labels to LabelBuilder; fix a label description
- Added cscleanup standalone tool for formatting C# source and project files without git operations
### Fixed
- Detect a `cleanup.files` entry that still exists in the template, report an error and abort

## [1.4.10] - 2026-04-24
### Added
- AI-Work, Urgent, High, Medium, Low, and On Hold labels for PR triage and priority tracking

## [1.4.9] - 2026-04-23
### Fixed
- Corrupting tags in partially maintained files

## [1.4.8] - 2026-04-22
### Added
- Template updater: maintain AI/instruction and partially-maintained files via section markers

## [1.4.7] - 2026-04-10
### Fixed
- Issue where projects were cached for too long

## [1.4.6] - 2026-03-16
### Changed
- SDK - Updated DotNet SDK to 10.0.200

## [1.4.5] - 2026-02-04
### Changed
- SDK - Updated DotNet SDK to 10.0.102

## [1.4.4] - 2025-11-20
### Changed
- Show full time as process can be long running

## [1.4.3] - 2025-11-12
### Changed
- Update global.json, before checking builds

## [1.4.2] - 2025-11-11
### Changed
- Better handling of locked repos

## [1.4.1] - 2025-11-07
### Changed
- Apply pre-release and release codeanalysis rulesets on builds

## [1.4.0] - 2025-10-29
### Added
- Cleanup support for removing now redundant SuppressMessage attributes

## [1.3.3] - 2025-10-23
### Fixed
- Moved repo setting load for global.json till after it's determined the repo has no dotnet files

## [1.3.2] - 2025-10-13
### Changed
- Fixing SDK version upgrade check

## [1.3.1] - 2025-09-23
### Changed
- Dependencies - Updated FunFair.BuildCheck to 474.2.1.1867

## [1.3.0] - 2025-09-23
### Added
- Support for slnx solutions
### Changed
- Dotnet 10
- Dependencies - Updated FunFair.BuildCheck to 474.2.0.1862

## [1.2.8] - 2025-09-11
### Changed
- SDK - Updated DotNet SDK to 9.0.305

## [1.2.7] - 2025-08-19
### Changed
- Dependencies - Updated CSharpier to 1.1.2
- Dependencies - Updated FunFair.BuildCheck to 474.1.5.1771

## [1.2.6] - 2025-08-12
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.212
- Dependencies - Updated Credfeto.Tsql.Formatter to 0.1.3.95
- SDK - Updated DotNet SDK to 9.0.304
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.7.0
- Dependencies - Updated Credfeto.Enumeration to 1.2.127.1366
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.135.1154
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.113.784
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.21.1364
- Dependencies - Updated FunFair.Test.Common to 6.1.285.1620
- Dependencies - Updated Credfeto.ChangeLog to 1.10.190.1404
- Dependencies - Updated Credfeto.Date to 1.1.137.1283
- Dependencies - Updated Credfeto.Package to 1.10.212.1812

## [1.2.3] - 2025-08-08
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.133.1257
- Dependencies - Updated FunFair.Test.Common to 6.1.281.1593
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.109.760
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.132.1132
- Dependencies - Updated Credfeto.Tsql.Formatter to 0.1.2.85
- Dependencies - Updated Credfeto.Package to 1.10.205.1779
- Dependencies - Updated Credfeto.ChangeLog to 1.10.183.1374
- Dependencies - Updated Credfeto.Enumeration to 1.2.123.1345
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.16.1341

## [1.2.2] - 2025-08-07
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.181.1367
- Dependencies - Updated Credfeto.Tsql.Formatter to 0.1.1.82
- Dependencies - Updated Credfeto.Enumeration to 1.2.122.1340
- Dependencies - Updated Credfeto.Date to 1.1.132.1254
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.131.1129
- Dependencies - Updated Meziantou.Analyzer to 2.0.211
- Dependencies - Updated Credfeto.Package to 1.10.204.1774

## [1.2.1] - 2025-08-06
### Changed
- Dependencies - Updated Philips.CodeAnalysis.DuplicateCodeAnalyzer to 1.6.4
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.6.4
- Dependencies - Updated Microsoft.Extensions to 9.0.8
- Dependencies - Updated Credfeto.Enumeration to 1.2.121.1337
- Dependencies - Updated Credfeto.ChangeLog to 1.10.180.1363
- Dependencies - Updated Credfeto.Date to 1.1.131.1251
- Dependencies - Updated Credfeto.Package to 1.10.202.1764
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.130.1126
- Extracted TrackingHashGenerator
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.108.756
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.14.1336

## [1.2.0] - 2025-08-05
### Added
- Dependency reduction
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.13.0.120203
- SDK - Updated DotNet SDK to 9.0.303

## [1.1.82] - 2025-07-11
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.205
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.6.3
- Dependencies - Updated Microsoft.Extensions to 9.0.7

## [1.1.81] - 2025-07-03
### Added
- TSQL Cleanup
### Changed
- Dependencies - Updated Credfeto.Tsql.Formatter to 0.1.0.9

## [1.1.80] - 2025-07-01
### Changed
- Ability to remove old workflows

## [1.1.79] - 2025-07-01
### Added
- template-config parameter and external template config
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.119.1263
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.107.685
- Dependencies - Updated CSharpier to 1.0.3
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.6.1242
- Dependencies - Updated Meziantou.Analyzer to 2.0.203
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.6.2
- Dependencies - Updated Credfeto.ChangeLog to 1.10.178.1288
- Dependencies - Updated Credfeto.Date to 1.1.130.1175
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.129.1055
- Dependencies - Updated Credfeto.Package to 1.10.200.1684
- Dependencies - Updated FunFair.Test.Common to 6.1.274.1486

## [1.1.78] - 2025-06-25
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.2.1228
- Dependencies - Updated Credfeto.ChangeLog to 1.10.170.1258
- Dependencies - Updated Credfeto.Date to 1.1.126.1154
- Dependencies - Updated Credfeto.Package to 1.10.199.1666
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.125.1033

## [1.1.77] - 2025-06-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.115.1242
- Dependencies - Updated Credfeto.ChangeLog to 1.10.169.1256

## [1.1.76] - 2025-06-19
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.1.1215
- Dependencies - Updated SonarAnalyzer.CSharp to 10.12.0.118525
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.124.1027
- Dependencies - Updated FunFair.Test.Common to 6.1.269.1462
- Dependencies - Updated Credfeto.Package to 1.10.198.1664

## [1.1.75] - 2025-06-17
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.168.1250
- Dependencies - Updated Credfeto.Date to 1.1.125.1148
- Dependencies - Updated Credfeto.Package to 1.10.197.1658
- Release Path

## [1.1.74] - 2025-06-17
### Changed
- Additional logging to diagnose why some things with no publishable exes are prohibited from release

## [1.1.73] - 2025-06-17
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.167.1247
- Dependencies - Updated Credfeto.Enumeration to 1.2.114.1235

## [1.1.72] - 2025-06-16
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.11.0.117924
- SDK - Updated DotNet SDK to 9.0.301
- Dependencies - Updated Credfeto.Enumeration to 1.2.113.1231
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.101.652
- Dependencies - Updated Meziantou.Analyzer to 2.0.202
- Dependencies - Updated xunit.analyzers to 1.22.0
- Dependencies - Updated xunit.runner.visualstudio to 3.1.1
- Dependencies - Updated xunit.v3 to 2.0.3
- Dependencies - Updated Credfeto.ChangeLog to 1.10.166.1244
- Dependencies - Updated Credfeto.Date to 1.1.124.1144
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.123.1022
- Dependencies - Updated Credfeto.Package to 1.10.196.1654
- Dependencies - Updated Microsoft.Extensions to 9.0.6

## [1.1.71] - 2025-06-04
### Fixed
- Fixing project properties detection
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.103.1193
- Dependencies - Updated Credfeto.ChangeLog to 1.10.146.1186

## [1.1.70] - 2025-06-04
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.145.1183
- Dependencies - Updated Credfeto.Date to 1.1.112.1102
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.111.980
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.90.612
- Dependencies - Updated Credfeto.Package to 1.10.175.1579

## [1.1.68] - 2025-06-03
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.111.1100
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.110.978
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.89.610
- Dependencies - Updated Credfeto.Package to 1.10.173.1573
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.14.1
- Dependencies - Updated Credfeto.ChangeLog to 1.10.144.1181

## [1.1.67] - 2025-06-02
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.101.1187
- Dependencies - Updated Credfeto.ChangeLog to 1.10.142.1176
- Dependencies - Updated FunFair.BuildVersion to 6.2.17.1375

## [1.1.66] - 2025-06-02
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.141.1170
- Dependencies - Updated Credfeto.Date to 1.1.110.1093
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.109.971
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.88.603
- Dependencies - Updated Credfeto.Package to 1.10.171.1563
- Dependencies - Updated Serilog.Extensions.Logging to 9.0.2

## [1.1.64] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.100.1181
- Dependencies - Updated Credfeto.ChangeLog to 1.10.140.1168

## [1.1.63] - 2025-06-01
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.139.1166
- Dependencies - Updated Credfeto.Date to 1.1.109.1091
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.87.601
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.108.969
- Dependencies - Updated Credfeto.Package to 1.10.169.1558

## [1.1.62] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.99.1179
- Dependencies - Updated Credfeto.ChangeLog to 1.10.138.1164

## [1.1.61] - 2025-05-31
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.137.1162
- Dependencies - Updated Credfeto.Date to 1.1.108.1089
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.107.967
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.86.599
- Dependencies - Updated Credfeto.Package to 1.10.167.1553

## [1.1.59] - 2025-05-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.98.1177
- Dependencies - Updated Credfeto.ChangeLog to 1.10.136.1160

## [1.1.58] - 2025-05-30
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.135.1158
- Dependencies - Updated Credfeto.Date to 1.1.107.1087
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.106.965
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.85.597
- Dependencies - Updated Credfeto.Package to 1.10.165.1548

## [1.1.57] - 2025-05-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.97.1173

## [1.1.56] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.133.1153
- Dependencies - Updated Credfeto.Date to 1.1.106.1083
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.105.961
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.84.593
- Dependencies - Updated Credfeto.Package to 1.10.163.1541

## [1.1.55] - 2025-05-29
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.96.1171
- Dependencies - Updated Credfeto.ChangeLog to 1.10.132.1151

## [1.1.54] - 2025-05-28
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.131.1149
- Dependencies - Updated Credfeto.Date to 1.1.105.1081
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.104.959
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.83.591
- Dependencies - Updated Credfeto.Package to 1.10.161.1536

## [1.1.53] - 2025-05-28
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.104.1078
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.103.956
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.82.588
- Dependencies - Updated Credfeto.Package to 1.10.159.1530
- Dependencies - Updated Credfeto.Enumeration to 1.2.95.1168
- Dependencies - Updated Credfeto.ChangeLog to 1.10.130.1146

## [1.1.50] - 2025-05-27
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.103.1075
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.102.953
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.81.585
- Dependencies - Updated Credfeto.Package to 1.10.157.1524
- Dependencies - Updated Credfeto.ChangeLog to 1.10.128.1141
- Dependencies - Updated Credfeto.Enumeration to 1.2.94.1165

## [1.1.48] - 2025-05-26
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.155.1519
- Dependencies - Updated Credfeto.Enumeration to 1.2.93.1163
- Dependencies - Updated Credfeto.ChangeLog to 1.10.126.1137

## [1.1.47] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.125.1135
- Dependencies - Updated Credfeto.Date to 1.1.102.1073
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.101.951
- Dependencies - Updated Credfeto.Package to 1.10.154.1516
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.80.583

## [1.1.46] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.92.1161
- Dependencies - Updated Credfeto.ChangeLog to 1.10.124.1133

## [1.1.45] - 2025-05-25
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.79.581
- Dependencies - Updated Credfeto.ChangeLog to 1.10.123.1131
- Dependencies - Updated Credfeto.Date to 1.1.101.1071
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.100.949
- Dependencies - Updated Credfeto.Package to 1.10.153.1514

## [1.1.44] - 2025-05-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.91.1159
- Dependencies - Updated Credfeto.ChangeLog to 1.10.122.1129
- Dependencies - Updated CSharpier to 1.0.2

## [1.1.43] - 2025-05-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.90.1157
- Dependencies - Updated Credfeto.ChangeLog to 1.10.121.1127
- Dependencies - Updated Credfeto.Date to 1.1.100.1069
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.99.947
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.78.579
- Dependencies - Updated Credfeto.Package to 1.10.151.1509

## [1.1.41] - 2025-05-20
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.115.1106
- Dependencies - Updated Credfeto.Date to 1.1.97.1054

## [1.1.40] - 2025-05-20
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.10.0.116381
- Removed reviewers from dependabot as deprecated by github
- Dependencies - Updated Credfeto.Date to 1.1.96.1053
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.14.0

## [1.1.39] - 2025-05-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.87.1134
- Dependencies - Updated Credfeto.ChangeLog to 1.10.114.1099

## [1.1.38] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.113.1097
- Dependencies - Updated Credfeto.Date to 1.1.95.1046
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.95.921
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.74.557

## [1.1.37] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.112.1095
- Dependencies - Updated Credfeto.Enumeration to 1.2.86.1132

## [1.1.36] - 2025-05-18
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.94.1044
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.94.919
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.73.555

## [1.1.35] - 2025-05-17
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.111.1091
- Dependencies - Updated Credfeto.Enumeration to 1.2.85.1130

## [1.1.34] - 2025-05-17
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.0.3
- Dependencies - Updated Credfeto.ChangeLog to 1.10.110.1089
- Dependencies - Updated Credfeto.Date to 1.1.93.1042
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.93.917
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.72.553

## [1.1.33] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.84.1127
- Dependencies - Updated Credfeto.ChangeLog to 1.10.109.1086

## [1.1.32] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.71.550

## [1.1.31] - 2025-05-16
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.108.1084
- Dependencies - Updated Credfeto.Date to 1.1.92.1039
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.92.914

## [1.1.30] - 2025-05-15
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.83.1123
- Dependencies - Updated Credfeto.ChangeLog to 1.10.107.1082
- Dependencies - Updated Credfeto.Date to 1.1.91.1037

## [1.1.29] - 2025-05-15
### Changed
- SDK - Updated DotNet SDK to 9.0.300
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.14.15
- Dependencies - Updated Credfeto.Enumeration to 1.2.82.1120
- Dependencies - Updated Credfeto.Date to 1.1.90.1034
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.70.545
- Dependencies - Updated Credfeto.ChangeLog to 1.10.106.1079
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.91.911

## [1.1.28] - 2025-05-14
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6581
- Dependencies - Updated SonarAnalyzer.CSharp to 10.9.0.115408
- Dependencies - Updated Meziantou.Analyzer to 2.0.201
- Dependencies - Updated xunit.runner.visualstudio to 3.1.0
- Dependencies - Updated xunit.v3 to 2.0.2
- Dependencies - Updated FunFair.CodeAnalysis to 7.1.0.1124
- Dependencies - Updated Microsoft.Sbom.Targets to 4.0.2
- Dependencies - Updated Microsoft.Extensions to 9.0.5
- Dependencies - Updated NuGet to 6.14.0

## [1.1.27] - 2025-04-29
### Fixed
- Unhandled exception in xml rewriter

## [1.1.26] - 2025-04-29
### Fixed
- Unhandled exception from CSharpier

## [1.1.25] - 2025-04-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.81.1087
- Dependencies - Updated Credfeto.ChangeLog to 1.10.104.1045

## [1.1.24] - 2025-04-28
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.102.1042
- Dependencies - Updated Credfeto.Date to 1.1.87.1001
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.89.879
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.68.513
- Dependencies - Updated Credfeto.Package to 1.10.145.1412

## [1.1.22] - 2025-04-27
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.143.1406
- Dependencies - Updated Credfeto.ChangeLog to 1.10.101.1039
- Dependencies - Updated Credfeto.Enumeration to 1.2.80.1084

## [1.1.21] - 2025-04-27
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.67.507
- Dependencies - Updated Credfeto.Date to 1.1.86.998
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.88.876

## [1.1.20] - 2025-04-26
### Changed
- Dependencies - Updated FunFair.BuildCheck to 474.1.2.1222

## [1.1.19] - 2025-04-26
### Changed
- Used CSharpier.Core to reformat files under our control

## [1.1.18] - 2025-04-25
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.100.1027
- Dependencies - Updated Credfeto.Package to 1.10.142.1389
- Dependencies - Updated Meziantou.Analyzer to 2.0.199

## [1.1.17] - 2025-04-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.79.1071
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.66.501

## [1.1.16] - 2025-04-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.78.1065
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.65.495
- Dependencies - Updated Credfeto.Date to 1.1.85.987
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.87.864
- Dependencies - Updated Credfeto.ChangeLog to 1.10.99.1019
- Dependencies - Updated Meziantou.Analyzer to 2.0.198
- Dependencies - Updated Credfeto.Package to 1.10.141.1386

## [1.1.14] - 2025-04-24
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.84.982
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.64.491
- Dependencies - Updated CSharpier.MSBuild to 1.0.0
- Dependencies - Updated Credfeto.ChangeLog to 1.10.97.1010
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.86.859
- Dependencies - Updated Credfeto.Package to 1.10.139.1371
- Dependencies - Updated FunFair.BuildCheck to 474.1.1.1209

## [1.1.13] - 2025-04-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.76.1049
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.62.480
- Dependencies - Updated Meziantou.Analyzer to 2.0.197
- Dependencies - Updated Credfeto.Date to 1.1.82.971
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.84.848
- Dependencies - Updated Credfeto.Package to 1.10.137.1354

## [1.1.12] - 2025-04-19
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.75.1045
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.61.476
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.79.1041
- Dependencies - Updated Credfeto.ChangeLog to 1.10.94.990
- Dependencies - Updated Credfeto.Date to 1.1.81.967
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.83.845
- Dependencies - Updated Credfeto.Package to 1.10.136.1349
- Dependencies - Updated FunFair.Test.Common to 6.1.268.1269

## [1.1.11] - 2025-04-16
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.82.838
- Dependencies - Updated FunFair.Test.Common to 6.1.267.1259
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.78.1039
- Dependencies - Updated Credfeto.ChangeLog to 1.10.93.984
- Dependencies - Updated Credfeto.Package to 1.10.135.1343
- Dependencies - Updated Credfeto.Enumeration to 1.2.74.1041
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.60.472
- Dependencies - Updated Credfeto.Date to 1.1.80.963

## [1.1.10] - 2025-04-12
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.72.1035
- Dependencies - Updated Credfeto.Date to 1.1.78.956
- Dependencies - Updated Meziantou.Analyzer to 2.0.196

## [1.1.9] - 2025-04-11
### Fixed
- Special case for publishable
### Changed
- SDK - Updated DotNet SDK to 9.0.203
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.58.459
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.76.1027
- Dependencies - Updated Meziantou.Analyzer to 2.0.195
- Dependencies - Updated SonarAnalyzer.CSharp to 10.8.0.113526
- Dependencies - Updated xunit.analyzers to 1.21.0
- Dependencies - Updated xunit.v3 to 2.0.1
- Dependencies - Updated Credfeto.ChangeLog to 1.10.91.972
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.81.829
- Dependencies - Updated Credfeto.Package to 1.10.132.1328
- Dependencies - Updated FunFair.BuildVersion to 6.2.16.1155
- Dependencies - Updated FunFair.Test.Common to 6.1.266.1250
- Dependencies - Updated Microsoft.Extensions to 9.0.4

## [1.1.8] - 2025-03-25
### Changed
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.61
- Dependencies - Updated Microsoft.Extensions to 9.0.3
- Dependencies - Updated Meziantou.Analyzer to 2.0.189
- SDK - Updated DotNet SDK to 9.0.202
- Dependencies - Updated Credfeto.Enumeration to 1.2.71.984
- Dependencies - Updated Credfeto.Package to 1.10.129.1274
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.57.416
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.74.984
- Dependencies - Updated Credfeto.Date to 1.1.77.912
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.80.786
- Dependencies - Updated FunFair.BuildCheck to 474.1.0.1140
- Dependencies - Updated FunFair.Test.Common to 6.1.265.1215
- Dependencies - Updated Serilog.Extensions.Logging to 9.0.1
- Dependencies - Updated Credfeto.ChangeLog to 1.10.89.932

## [1.1.7] - 2025-03-17
### Changed
Dependencies - Updated Credfeto.Package to 1.10.124.1234
Dependencies - Updated FunFair.Test.Common to 6.1.262.1177
Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.56.380
Dependencies - Updated Credfeto.Date to 1.1.75.877
Dependencies - Updated Credfeto.Extensions.Linq to 1.0.78.751

## [1.1.6] - 2025-03-05
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.13.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.55.367
- Dependencies - Updated SonarAnalyzer.CSharp to 10.7.0.110445
- Dependencies - Updated Credfeto.Package to 1.10.123.1229
- Dependencies - Updated FunFair.Test.Common to 6.1.261.1171
- Dependencies - Updated NuGet to 6.13.2
- Dependencies - Updated Credfeto.Enumeration to 1.2.67.955

## [1.1.4] - 2025-02-21
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.121.1209
- Dependencies - Updated FunFair.Test.Common to 6.1.258.1152
- Dependencies - Updated Meziantou.Analyzer to 2.0.188

## [1.1.2] - 2025-02-14
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.54.350
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.67.921
- Dependencies - Updated Meziantou.Analyzer to 2.0.187
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.13.2
- Dependencies - Updated Roslynator.Analyzers to 4.13.0
- Dependencies - Updated Microsoft.Extensions to 9.0.2
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.13.0
- Dependencies - Updated NuGet to 6.13.1
- Dependencies - Updated Credfeto.Date to 1.1.74.856
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.77.730

## [1.1.1] - 2025-02-12
### Fixed
- Dependabot package ignore list so it doesn't generate duplicates

## [1.1.0] - 2025-02-12
### Added
- Csharppier and CSharpier_Check:true to builds
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.67.907
- Dependencies - Updated Microsoft.Sbom.Targets to 3.1.0
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.53.337
- Dependencies - Updated Credfeto.Date to 1.1.73.838
- Dependencies - Updated xunit.analyzers to 1.20.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.2
- Dependencies - Updated Credfeto.Package to 1.10.120.1183
- Dependencies - Updated FunFair.Test.Common to 6.1.257.1137
- SDK - Updated DotNet SDK to 9.0.200

## [1.0.106] - 2025-02-04
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.118.1173
- Dependencies - Updated Credfeto.Enumeration to 1.2.66.909

## [1.0.105] - 2025-02-03
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.86.839
- Dependencies - Updated Credfeto.Date to 1.1.72.832
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.76.703
- Dependencies - Updated Credfeto.Package to 1.10.117.1170
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.52.332

## [1.0.104] - 2025-02-03
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.65.902
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.66.900
- Dependencies - Updated Credfeto.ChangeLog to 1.10.85.832
- Dependencies - Updated Credfeto.Package to 1.10.116.1163
- Dependencies - Updated FunFair.Test.Common to 6.1.255.1124

## [1.0.103] - 2025-02-01
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 10.6.0.109712
- Dependencies - Updated FunFair.Test.Common to 6.1.254.1118
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.51.325
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.65.898

## [1.0.102] - 2025-01-29
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.115.1150
- Dependencies - Updated Roslynator.Analyzers to 4.12.11

## [1.0.101] - 2025-01-28
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.84.819
- Dependencies - Updated Credfeto.Date to 1.1.71.814
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.75.685

## [1.0.100] - 2025-01-28
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.64.889
- Dependencies - Updated Credfeto.ChangeLog to 1.10.83.817
- Dependencies - Updated Credfeto.Date to 1.1.70.812
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.74.683
- Dependencies - Updated Credfeto.Package to 1.10.114.1148

## [1.0.99] - 2025-01-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.63.887
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.50.312
- Dependencies - Updated Credfeto.ChangeLog to 1.10.82.814
- Dependencies - Updated Credfeto.Date to 1.1.69.810
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.73.681
- Dependencies - Updated Credfeto.Package to 1.10.112.1141

## [1.0.98] - 2025-01-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.62.883
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.64.879
- Dependencies - Updated Credfeto.Date to 1.1.68.806
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.72.677
- Dependencies - Updated FunFair.Test.Common to 6.1.253.1102
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.49.309

## [1.0.97] - 2025-01-26
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.61.881
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.48.307
- Dependencies - Updated Credfeto.Date to 1.1.67.804
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.71.675
- Dependencies - Updated Credfeto.ChangeLog to 1.10.81.809
- Dependencies - Updated Credfeto.Package to 1.10.111.1136

## [1.0.96] - 2025-01-25
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.110.1132

## [1.0.95] - 2025-01-25
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.60.877
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.47.303
- Dependencies - Updated Credfeto.Date to 1.1.66.800
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.70.671
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.63.876
- Dependencies - Updated FunFair.Test.Common to 6.1.252.1099

## [1.0.94] - 2025-01-24
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.79.798
- Dependencies - Updated Credfeto.Package to 1.10.109.1123

## [1.0.93] - 2025-01-24
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.59.872
- Dependencies - Updated Credfeto.Date to 1.1.65.795
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.46.298
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.69.666

## [1.0.92] - 2025-01-23
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.78.792
- Dependencies - Updated Credfeto.Package to 1.10.108.1116
- Dependencies - Updated FunFair.Test.Common to 6.1.250.1092
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.61.870

## [1.0.91] - 2025-01-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.58.866
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.68.660
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.45.292

## [1.0.90] - 2025-01-22
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.107.1107
- Dependencies - Updated Credfeto.ChangeLog to 1.10.77.785
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.59.864
- Dependencies - Updated FunFair.Test.Common to 6.1.249.1087

## [1.0.89] - 2025-01-22
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.57.857
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.44.283
- Dependencies - Updated Credfeto.Date to 1.1.63.780
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.67.651
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.58.861
- Dependencies - Updated FunFair.Test.Common to 6.1.248.1085

## [1.0.88] - 2025-01-21
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.55.854
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.43.281
- Dependencies - Updated Credfeto.Date to 1.1.62.778
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.66.649
- Dependencies - Updated Credfeto.Package to 1.10.106.1100
- Dependencies - Updated Credfeto.ChangeLog to 1.10.76.779

## [1.0.87] - 2025-01-20
### Changed
- SDK - Updated DotNet SDK to 9.0.102
- Dependencies - Updated Microsoft.Extensions to 9.0.1
- Dependencies - Updated Credfeto.Enumeration to 1.2.54.847
- Dependencies - Updated Credfeto.ChangeLog to 1.10.74.768
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.57.858
- Dependencies - Updated FunFair.Test.Common to 6.1.247.1082
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.42.276
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.65.645

## [1.0.85] - 2025-01-13
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.41.250
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.64.618
- Dependencies - Updated Credfeto.Enumeration to 1.2.53.824
- Dependencies - Updated xunit.analyzers to 1.19.0
- Dependencies - Updated xunit.runner.visualstudio to 3.0.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.186
- Dependencies - Updated SonarAnalyzer.CSharp to 10.5.0.109200
- Dependencies - Updated Credfeto.ChangeLog to 1.10.73.752
- Dependencies - Updated Credfeto.Date to 1.1.61.756

## [1.0.84] - 2025-01-08
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.59.744
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.63.614
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.40.246
- Dependencies - Updated Credfeto.Package to 1.10.103.1057
- Dependencies - Updated Credfeto.ChangeLog to 1.10.70.738
- Dependencies - Updated Credfeto.Enumeration to 1.2.52.820
- Dependencies - Updated Meziantou.Analyzer to 2.0.185
- Dependencies - Updated xunit to 2.9.3

## [1.0.82] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.68.734
- Dependencies - Updated Credfeto.Package to 1.10.101.1052
- Dependencies - Updated Credfeto.Enumeration to 1.2.51.818

## [1.0.81] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.100.1050
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.39.244

## [1.0.80] - 2025-01-07
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.99.1046
- Dependencies - Updated Microsoft.Sbom.Targets to 3.0.1
- Dependencies - Updated Credfeto.ChangeLog to 1.10.67.730
- Dependencies - Updated Credfeto.Date to 1.1.58.740
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.62.610
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.53.833

## [1.0.79] - 2025-01-06
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.50.814
- Dependencies - Updated Credfeto.ChangeLog to 1.10.66.727

## [1.0.78] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.65.725
- Dependencies - Updated Credfeto.Date to 1.1.57.737
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.38.239
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.61.607
- Dependencies - Updated Credfeto.Package to 1.10.98.1043

## [1.0.77] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.49.812
- Dependencies - Updated Credfeto.ChangeLog to 1.10.64.723

## [1.0.76] - 2025-01-05
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.63.721
- Dependencies - Updated Credfeto.Date to 1.1.56.735
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.37.237
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.60.605
- Dependencies - Updated Credfeto.Package to 1.10.96.1038

## [1.0.74] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.94.1033
- Dependencies - Updated Credfeto.Enumeration to 1.2.48.810
- Dependencies - Updated Credfeto.ChangeLog to 1.10.62.719

## [1.0.73] - 2025-01-04
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.61.717
- Dependencies - Updated Credfeto.Date to 1.1.55.733
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.59.603
- Dependencies - Updated Credfeto.Package to 1.10.93.1030
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.36.235

## [1.0.72] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.60.713
- Dependencies - Updated Credfeto.Enumeration to 1.2.47.806

## [1.0.71] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.59.711
- Dependencies - Updated Credfeto.Date to 1.1.54.729
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.58.599
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.35.231
- Dependencies - Updated Credfeto.Package to 1.10.92.1026

## [1.0.69] - 2025-01-03
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.58.709
- Dependencies - Updated Credfeto.Enumeration to 1.2.46.804

## [1.0.68] - 2025-01-02
### Fixed
- Excluded gennerated source
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.53.725
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.57.595
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.34.227
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.52.823
- Dependencies - Updated FunFair.Test.Common to 6.1.242.1044
- Dependencies - Updated Credfeto.Package to 1.10.90.1021

## [1.0.67] - 2025-01-02
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.88.1014
- Dependencies - Updated Credfeto.Enumeration to 1.2.45.800

## [1.0.66] - 2025-01-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.44.798
- Dependencies - Updated Credfeto.Package to 1.10.87.1011
- Dependencies - Updated Credfeto.Date to 1.1.52.723
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.56.593
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.33.225

## [1.0.65] - 2024-12-31
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.184
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6495

## [1.0.64] - 2024-12-31
### Changed
- If repo is locked when trying to open then destroy it and re-clone it

## [1.0.63] - 2024-12-18
### Changed
- SDK - Updated DotNet SDK to 9.0.101
- Dependencies - Updated Credfeto.Enumeration to 1.2.43.772
- Dependencies - Updated Roslynator.Analyzers to 4.12.10
- Dependencies - Updated SonarAnalyzer.CSharp to 10.4.0.108396
- Dependencies - Updated xunit.analyzers to 1.18.0
- Dependencies - Updated Credfeto.ChangeLog to 1.10.57.691
- Dependencies - Updated Credfeto.Date to 1.1.50.696
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.54.566
- Dependencies - Updated Credfeto.Package to 1.10.86.998
- Dependencies - Updated FunFair.BuildCheck to 474.0.22.923
- Dependencies - Updated FunFair.Test.Common to 6.1.241.1032
- Dependencies - Updated Serilog.Extensions.Logging to 9.0.0

## [1.0.62] - 2024-12-04
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.40.746
- Dependencies - Updated Credfeto.ChangeLog to 1.10.51.655
- Dependencies - Updated Credfeto.Date to 1.1.47.675
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.51.546
- Dependencies - Updated Credfeto.Package to 1.10.79.939
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.28.176

## [1.0.60] - 2024-12-03
### Changed
- Dependencies - Updated LibGit2Sharp to 0.31.0
- Dependencies - Updated Credfeto.Date to 1.1.46.673
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.50.544
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.27.174
- Dependencies - Updated Credfeto.ChangeLog to 1.10.50.653
- Dependencies - Updated Credfeto.Package to 1.10.78.937

## [1.0.58] - 2024-12-03
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.45.671
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.26.172
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.49.542
- Dependencies - Updated Credfeto.Package to 1.10.76.932
- Dependencies - Updated Credfeto.ChangeLog to 1.10.49.649
- Dependencies - Updated Credfeto.Enumeration to 1.2.39.744

## [1.0.55] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.38.742
- Dependencies - Updated Credfeto.ChangeLog to 1.10.47.645

## [1.0.54] - 2024-12-02
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.46.643
- Dependencies - Updated Credfeto.Date to 1.1.44.669
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.48.540
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.25.170
- Dependencies - Updated Credfeto.Package to 1.10.74.927

## [1.0.52] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.37.740
- Dependencies - Updated Credfeto.ChangeLog to 1.10.45.641

## [1.0.51] - 2024-12-01
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.24.168
- Dependencies - Updated Credfeto.ChangeLog to 1.10.44.639
- Dependencies - Updated Credfeto.Date to 1.1.43.667
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.47.538
- Dependencies - Updated Credfeto.Package to 1.10.72.922

## [1.0.50] - 2024-11-30
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.36.738
- Dependencies - Updated Credfeto.ChangeLog to 1.10.43.637

## [1.0.49] - 2024-11-30
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.42.635
- Dependencies - Updated Credfeto.Date to 1.1.42.665
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.23.166
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.46.536
- Dependencies - Updated Credfeto.Package to 1.10.70.917

## [1.0.48] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.41.663
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.22.164
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.45.534
- Dependencies - Updated Credfeto.Package to 1.10.68.912
- Dependencies - Updated Credfeto.ChangeLog to 1.10.41.633
- Dependencies - Updated Credfeto.Enumeration to 1.2.35.736

## [1.0.47] - 2024-11-29
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.66.907
- Dependencies - Updated Credfeto.ChangeLog to 1.10.39.629
- Dependencies - Updated Credfeto.Enumeration to 1.2.34.734

## [1.0.46] - 2024-11-28
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.182
- Dependencies - Updated Credfeto.ChangeLog to 1.10.38.627
- Dependencies - Updated Credfeto.Date to 1.1.40.661
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.44.532
- Dependencies - Updated Credfeto.Package to 1.10.65.904
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.21.162

## [1.0.45] - 2024-11-27
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.33.729
- Dependencies - Updated Credfeto.ChangeLog to 1.10.37.622

## [1.0.44] - 2024-11-27
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.181
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.20.155
- Dependencies - Updated SonarAnalyzer.CSharp to 10.3.0.106239
- Dependencies - Updated Credfeto.ChangeLog to 1.10.36.618
- Dependencies - Updated Credfeto.Date to 1.1.39.654
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.43.525
- Dependencies - Updated Credfeto.Package to 1.10.64.899

## [1.0.43] - 2024-11-26
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.38.650
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.42.521
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.19.151
- Dependencies - Updated Credfeto.Package to 1.10.62.890
- Dependencies - Updated Credfeto.ChangeLog to 1.10.35.614
- Dependencies - Updated Credfeto.Enumeration to 1.2.32.723

## [1.0.41] - 2024-11-25
### Changed
- Dependencies - Updated Credfeto.Date to 1.1.37.647
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.41.518
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.18.148
- Dependencies - Updated Credfeto.Package to 1.10.60.884
- Dependencies - Updated Credfeto.ChangeLog to 1.10.33.609
- Dependencies - Updated Credfeto.Enumeration to 1.2.31.720

## [1.0.40] - 2024-11-24
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.58.879
- Dependencies - Updated Credfeto.ChangeLog to 1.10.31.605
- Dependencies - Updated Credfeto.Enumeration to 1.2.30.718

## [1.0.39] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.30.603
- Dependencies - Updated Credfeto.Date to 1.1.36.645
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.40.516
- Dependencies - Updated Credfeto.Package to 1.10.57.876
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.17.146

## [1.0.38] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.29.716
- Dependencies - Updated Credfeto.ChangeLog to 1.10.29.601

## [1.0.37] - 2024-11-23
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.28.600
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.39.514
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.16.144
- Dependencies - Updated Credfeto.Package to 1.10.56.874

## [1.0.36] - 2024-11-22
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.27.597
- Dependencies - Updated Credfeto.Enumeration to 1.2.28.714

## [1.0.35] - 2024-11-22
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.15.141
- Dependencies - Updated Credfeto.ChangeLog to 1.10.26.595
- Dependencies - Updated Credfeto.Date to 1.1.34.641
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.38.511
- Dependencies - Updated Credfeto.Package to 1.10.54.868

## [1.0.34] - 2024-11-21
### Changed
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.12.19
- Dependencies - Updated FunFair.Test.Common to 6.1.239.979
- Dependencies - Updated Microsoft.Extensions to 9.0.0
- Dependencies - Updated NuGet to 6.12.1
- Dependencies - Updated Meziantou.Analyzer to 2.0.180
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.12.0
- Dependencies - Updated Credfeto.Date to 1.1.33.637
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.37.507
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.14.137
- Dependencies - Updated Credfeto.Package to 1.10.52.863
- Dependencies - Updated Credfeto.ChangeLog to 1.10.25.593
- Dependencies - Updated Credfeto.Enumeration to 1.1.26.710

## [1.0.32] - 2024-11-15
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.48.818
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.32.711
- Dependencies - Updated Credfeto.ChangeLog to 1.10.22.554
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.11.111
- Dependencies - Updated FunFair.Test.Common to 6.1.238.970
- SDK - Updated DotNet SDK to 9.0.100
- Dependencies - Updated Microsoft.Extensions to 9.0.0

## [1.0.31] - 2024-11-10
### Changed
- Dependencies - Updated xunit.analyzers to 1.17.0
- Dependencies - Updated Credfeto.Enumeration to 1.1.22.677
- Dependencies - Updated Credfeto.Date to 1.1.31.603
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.34.475
- Dependencies - Updated Meziantou.Analyzer to 2.0.178

## [1.0.30] - 2024-11-01
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.9
- Dependencies - Updated NSubstitute to 5.3.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.177
- Dependencies - Updated Serilog.Enrichers.Demystifier to 1.0.3
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.30.688
- Dependencies - Updated FunFair.Test.Common to 6.1.236.948
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.9.87
- Dependencies - Updated Credfeto.Date to 1.1.30.585
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.33.457
- Dependencies - Updated Credfeto.Enumeration to 1.1.21.661
- Release config tests

## [1.0.29] - 2024-10-23
### Changed
- SDK - Updated DotNet SDK to 9.0.100-rc.2.24474.11
- Dependencies - Updated Roslynator.Analyzers to 4.12.8
- Dependencies - Updated Microsoft.Extensions to 8.0.10
- Dependencies - Updated NuGet to 6.11.1
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.2.16
- Dependencies - Updated Credfeto.Enumeration to 1.1.14.596
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.24.635
- Dependencies - Updated Meziantou.Analyzer to 2.0.173
- Dependencies - Updated Credfeto.Date to 1.1.24.528
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.27.401
- Dependencies - Updated FunFair.Test.Common to 6.1.228.895
- Common code for file based code cleanup

## [1.0.28] - 2024-10-02
### Changed
- Added support for the build & deploy labels to switch to ubuntu latest

## [1.0.27] - 2024-09-30
### Added
- Initial Cleanup for project files

## [1.0.26] - 2024-09-29
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.24.345
- Dependencies - Updated xunit to 2.9.2
- SDK - Updated to Dotnet 9.0 RC1

## [1.0.25] - 2024-09-25
### Changed
- Dependencies - Updated ThisAssembly.AssemblyInfo to 1.5.0
- Dependencies - Updated Microsoft.Extensions to 8.0.8
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.11.20
- Dependencies - Updated SonarAnalyzer.CSharp to 9.32.0.97167
- SDK - Updated DotNet SDK to 8.0.401
- Dependencies - Updated xunit.analyzers to 1.16.0
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.11.1
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.23.533
- Dependencies - Updated Credfeto.Date to 1.1.21.444
- Dependencies - Updated FunFair.Test.Common to 6.1.69.630
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.23.319
- Dependencies - Updated Meziantou.Analyzer to 2.0.168
- Dependencies - Updated xunit to 2.9.1
- Dependencies - Updated Roslynator.Analyzers to 4.12.6
- Checking SDK Versions so it does not overwrite a newer one with an older one

## [1.0.24] - 2024-07-25
### Fixed
- Excluded unmerged dotnet sdk preview branches from prohibiting a release
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.161

## [1.0.23] - 2024-07-13
### Fixed
- Quotes in labeler.yml generation
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.7.384
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.10.48
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.10.0
- Dependencies - Updated Roslynator.Analyzers to 4.12.4
- Dependencies - Updated Serilog.Sinks.Console to 6.0.0
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.18.436
- Dependencies - Updated Serilog.Enrichers.Thread to 4.0.0
- Dependencies - Updated Serilog.Enrichers.Process to 3.0.0
- Dependencies - Updated Serilog.Enrichers.Environment to 3.0.1
- Dependencies - Updated CSharpIsNullAnalyzer to 0.1.593
- Dependencies - Updated xunit.analyzers to 1.15.0
- Dependencies - Updated xunit.runner.visualstudio to 2.8.2
- Dependencies - Updated xunit to 2.9.0
- SDK - Updated DotNet SDK to 8.0.303
- Dependencies - Updated Meziantou.Analyzer to 2.0.160
- Dependencies - Updated Microsoft.Extensions to 8.0.7
- Dependencies - Updated FunFair.Test.Common to 6.1.62.556
- Dependencies - Updated SonarAnalyzer.CSharp to 9.29.0.95321
- Dependencies - Updated FunFair.BuildCheck to 474.0.21.530

## [1.0.22] - 2024-05-16
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.12.1
- Dependencies - Updated xunit.analyzers to 1.12.0
- Dependencies - Updated xunit.runner.visualstudio to 2.5.8
- Dependencies - Updated xunit to 2.7.1
- Dependencies - Updated Credfeto.Enumeration to 1.1.6.354
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.11
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.14.369
- Dependencies - Updated FunFair.Test.Common to 6.1.51.455
- Dependencies - Updated SonarAnalyzer.CSharp to 9.24.0.89429
- Dependencies - Updated FunFair.BuildCheck to 474.0.20.429
- SDK - Updated DotNet SDK to 8.0.300

## [1.0.21] - 2024-04-10
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.1.5.315
- Dependencies - Updated Meziantou.Analyzer to 2.0.146
- Dependencies - Updated Roslynator.Analyzers to 4.12.0
- Dependencies - Updated LibGit2Sharp to 0.30.0
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.40
- Dependencies - Updated SonarAnalyzer.CSharp to 9.23.1.88495
- Dependencies - Updated Microsoft.Extensions to 8.0.4
- SDK - Updated DotNet SDK to 8.0.204
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.13.341

## [1.0.20] - 2024-03-08
### Added
- Cloning of Directory.build.props and other files in the src folder

## [1.0.19] - 2024-02-26
### Fixed
- Regex for Dotnet SDK updates

## [1.0.18] - 2024-02-24
### Fixed
- DotNet SDK version update

## [1.0.17] - 2024-02-19
### Fixed
- Corrected dependabot for nuget

## [1.0.16] - 2024-02-16
### Added
- Support for dependabot

## [1.0.15] - 2024-02-15
### Changed
- Dependencies - Updated Credfeto.Enumeration.Source.Generation to 1.1.3.296
- Dependencies - Updated Microsoft.VisualStudio.Threading.Analyzers to 17.9.28
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.16.122
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.8.274
- Dependencies - Updated FunFair.Test.Common to 6.1.41.357
- Dependencies - Updated Meziantou.Analyzer to 2.0.141
- Dependencies - Updated NSubstitute.Analyzers.CSharp to 1.0.17
- Dependencies - Updated Credfeto.Date to 1.1.13.250

## [1.0.14] - 2024-02-07
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.19.0.84025
- Dependencies - Updated Microsoft.NET.Test.Sdk to 17.9.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.140

## [1.0.13] - 2024-01-29
### Fixed
- Search of files for actions to be recursive
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.18.0.83559
- Dependencies - Updated Meziantou.Analyzer to 2.0.139

## [1.0.12] - 2024-01-26
### Fixed
- File updates with modification

## [1.0.11] - 2024-01-25
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.10.0
- Updated logging

## [1.0.10] - 2024-01-24
### Changed
- Dependencies - Updated SonarAnalyzer.CSharp to 9.17.0.82934
- Dependencies - Updated Meziantou.Analyzer to 2.0.138
- Conditionally change self hosted runners to github hosted runners when updating workflows

## [1.0.9] - 2024-01-22
### Added
- Copying simple items from template if missing or unchanged
- Copying resharper settings from template if missing or unchanged
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.136

## [1.0.8] - 2024-01-15
### Added
- Basic template update support for .net repos (SDK version)
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.9.0
- Dependencies - Updated Meziantou.Analyzer to 2.0.136
- Dependencies - Updated xunit.analyzers to 1.10.0
- Dependencies - Updated xunit to 2.6.6
- Dependencies - Updated FunFair.Test.Common to 6.1.39.333

## [1.0.7] - 2024-01-10
### Added
- Detection of installed dotnet sdk versions
- Explicit check for Dotnet SDK being installed by the template
### Changed
- Dependencies - Updated Roslynator.Analyzers to 4.8.0
- Dependencies - Updated xunit.analyzers to 1.9.0
- Dependencies - Updated xunit to 2.6.5
- Dependencies - Updated FunFair.CodeAnalysis to 7.0.6.239
- Dependencies - Updated FunFair.Test.Common to 6.1.33.320
- Dependencies - Updated Meziantou.Analyzer to 2.0.135
- Dependencies - Updated Microsoft.Extensions to 8.0.1

## [1.0.6] - 2024-01-05
### Fixed
- Rebuild cached packages list before processing to ensure the latest of all packages is available
### Changed
- Dependencies - Updated Credfeto.Package to 1.10.45.303

## [1.0.5] - 2024-01-04
### Changed
- Better logging

## [1.0.4] - 2024-01-02
### Fixed
- Unhandled exception when resetting to main branch
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.132

## [1.0.3] - 2023-12-30
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.128
- Dependencies - Updated FunFair.Test.Common to 6.1.27.296
- Switched to use Cocona instead of CommandLineParser

## [1.0.2] - 2023-12-28
### Added
- Ability to load repositories list from a URL
- Ability to load package config list from a URL
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.15.6169
- Dependencies - Updated FunFair.Test.Common to 6.1.27.296

## [1.0.1] - 2023-12-24
### Added
- Pre-loading and updating cached packages before processing repo to avoid lots of additional updates
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.19.111

## [1.0.0] - 2023-12-24
### Added
- Initial bulk package update
### Changed
- Dependencies - Updated Meziantou.Analyzer to 2.0.127
- Dependencies - Updated Philips.CodeAnalysis.MaintainabilityAnalyzers to 1.5.0
- Dependencies - Updated SmartAnalyzers.CSharpExtensions.Annotations to 4.2.9
- Dependencies - Updated SonarAnalyzer.CSharp to 9.16.0.82469
- Dependencies - Updated xunit.analyzers to 1.8.0
- Dependencies - Updated FunFair.Test.Common to 6.1.23.276
- Dependencies - Updated TeamCity.VSTest.TestAdapter to 1.0.39
- Dependencies - Updated xunit to 2.6.4
- Dependencies - Updated xunit.runner.visualstudio to 2.5.6
- Dependencies - Updated Credfeto.Package to 1.10.44.293
- Dependencies - Updated FunFair.BuildCheck to 474.0.17.246
- Dependencies - Updated FunFair.BuildVersion to 6.2.15.250

## [0.0.0] - Project created