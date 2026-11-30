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
### Changed
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.152.1921
### Deprecated
### Removed
### Deployment Changes

<!--
Releases that have at least been deployed to staging, BUT NOT necessarily released to live.  Changes should be moved from [Unreleased] into here as they are merged into the appropriate release branch
-->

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
- Template update now removes the files listed in cleanup.files first for every repository, including those without a changelog, independent of later update steps, and logs each file it removes (#360)
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.166.2629

## [1.5.34] - 2026-11-25
### Changed
- The updaterepo command-line tool now uses a lightweight custom command-line runner instead of Cocona, and gains a --self-test command to verify the installed tool works. Trimming, Native AOT-style analysers and IsAotCompatible are enabled for the libraries, and each runtime identifier is packed as self-contained ReadyToRun (Native AOT and trimming are not yet possible, as IL2026 in FunFair.BuildCheck.Runner blocks them, so PublishAot stays disabled).
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.172.2273
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.149.1891

## [1.5.33] - 2026-11-25
### Fixed
- Bulk cleanup compares file content case-sensitively, and the formatter de-duplicates input paths case-sensitively on Linux, so case-only changes and files whose names differ only by case are no longer dropped
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.165.2617

## [1.5.32] - 2026-11-24
### Fixed
- SDK and package updates no longer add or remove CHANGELOG.md entries for *-template repositories (issue #351)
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
- Dependency reducer: recompute allPackageIds after each removal so guard packages (Serilog, JWT) are released once their partners are removed
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.30.2708
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.168.2245
- cscleanup is now published as self-contained ReadyToRun tool packages for linux-x64 and linux-arm64 only, instead of native AOT, because third-party trimming and AOT warnings block native AOT publishing; Windows and macOS runtime identifiers are no longer published
- cscleanup now runs with InvariantGlobalization enabled, and its package includes a readme and project URL metadata
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.145.1863
- Formatter and cleanup directory scans now skip .git, bin and obj folders during enumeration and treat bin as generated output, so build-output copies are no longer processed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.217.2983

## [1.5.24] - 2026-11-18
### Changed
- Dependencies - Updated Credfeto.Enumeration to 1.2.161.2590
- Dependencies - Updated Serilog.Extensions.Logging to 11.0.0
- Moved HTTP client resilience from deprecated Microsoft.Extensions.Http.Polly to Microsoft.Extensions.Http.Resilience (timeout and 3 constant-delay retries) in Git, Packages, Release and TemplateUpdate
- Internal library projects are no longer packable; only the updaterepo and cscleanup tool packages are published
- (build) Removed the transitive Microsoft.Gen.Logging analyzer to avoid clashing with the built-in logging source generator

## [1.5.23] - 2026-11-18
### Added
- Added a --self-test switch to cscleanup that proves the tool can start without doing any work
### Fixed
- check-dependencies now commits each successful dependency removal instead of leaving it uncommitted in the working tree (#322)
- DependencyReducer source scans now ignore obj/ and bin/ folders (#252)
### Changed
- Dependencies - Updated FunFair.CodeAnalysis to 7.2.29.2704
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.144.1853
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.167.2236
- BulkCodeCleanUp design comment now describes actual behaviour (no per-solution branches or JetBrains cleanup steps) (#321)
- Dependencies - Updated FunFair.BuildCheck to 474.2.22.2985

## [1.5.22] - 2026-11-16
### Fixed
- Mirror folders are now copied correctly when the work folder is passed as a relative path (#235)
- Refresh the remote's HEAD (git remote set-head --auto, after fetch) before resolving the default branch so renamed default branches are detected (#222)
- cscleanup (Repo.Formatter) now runs NormaliseReferenceMetadata on .csproj files, matching code-cleanup (#324)
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.166.2220
- Dependencies - Updated Credfeto.Version.Information.Generator to 1.0.143.1843
- Dependencies - Updated Meziantou.Analyzer to 3.0.341
- Dependabot YAML writing is consolidated in DependabotConfigWriter (renamed from DependabotGroupWriter), and DependaBotConfigBuilder now only detects ecosystems (#331)
- Dependencies - Updated Credfeto.Enumeration to 1.2.160.2579
- Removed the unused global.json rollForward setting from DotNetVersionSettings (#323)
### Removed
- The unused global.json rollForward setting is no longer read, as it had no effect on SDK selection (#323)

## [1.5.21] - 2026-11-15
### Fixed
- Package updates now pick the highest version using SemVer-aware comparison, so a stable release is no longer replaced by a prerelease of the same version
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
- TrackingItemsConverter now throws JsonException for non-string tokens and case-insensitive duplicate keys in tracking.json so TrackingCache recovers from corrupt tracking.json instead of crashing (#218)
- dotnet build, test and publish now pass their arguments individually, so project and solution paths containing spaces are no longer split into separate arguments (#254)
- BulkDependencyReducer, BulkCodeCleanUp and BulkTemplateUpdater now write the tracking content hash instead of raw HeadRev to the shared tracking cache (#299)
- cscleanup and code-cleanup now keep each file's existing line endings (CRLF or LF) when formatting C#, project and SQL files, rather than letting the formatter's output decide them, so a working copy no longer drifts from what is committed (#374)
### Changed
- Dependencies - Updated Credfeto.Extensions.Linq to 1.0.164.2139
- Dependency reducer: reuse one repo-level XML cache for the whole run, evicting each project's entry once it is rewritten, instead of building a new cache for every project (#253)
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
- Formatter glob patterns without a directory prefix (e.g. "Foo*.cs") are matched against the current directory correctly instead of being mis-sliced by its length, which previously caused no-match or wrong-file results
- Generated dependabot npm section now emits a valid directory value (e.g. "/") for a root-level package.json instead of an empty string, and normalizes directory separators to forward slashes, so GitHub no longer rejects the generated dependabot.yml
- Tracking hash generator no longer includes generated obj/bin/.git files, so no-change detection works reliably
- GitRepositoryFactory now deletes and re-clones when the working directory exists but is not a valid git repository (Repository.Discover returned null) instead of throwing ArgumentNullException, so a broken working directory no longer blocks the repository permanently; if the re-clone does not produce a repository, a descriptive GitException is thrown (#219)
### Changed
- Dependencies - Updated Nullable.Extended.Analyzer to 1.19.0
- Dependencies - Updated FunFair.Test to 6.4.7.2960
- Dependencies - Updated FunFair.Test.Source.Generator to 6.4.7.2960
- Dependencies - Updated Microsoft.Extensions to 10.0.14
- Dependencies - Updated Credfeto.Enumeration to 1.2.156.2472
- Dependencies - Updated Meziantou.Analyzer to 3.0.318

## [1.5.18] - 2026-10-29
### Added
- Generated Dependabot config now groups vitest and @vitest/* version and security updates into a single PR for each npm/yarn directory
### Changed
- Replaced em dash characters with plain punctuation across this repository's own documentation, code comments, tests, and label definitions, so generated text no longer contains them
- The never-close label description now uses a semicolon instead of an em dash; managed repositories pick up the new description on their next update-template run
- Resynced the label descriptions in docs/github-labels.md to match the generated labels
- Dependencies - Updated Nullable.Extended.Analyzer to 1.17.1
- Dependencies - Updated FunFair.BuildCheck to 474.2.21.2862
- SDK - Updated DotNet SDK to 10.0.403
- Dependencies - Updated Meziantou.Analyzer to 3.0.317

## [1.5.17] - 2026-10-22
### Fixed
- Formatter glob patterns without a directory prefix (e.g. "Foo*.cs") are matched against the current directory correctly instead of being mis-sliced by its length, which previously caused no-match or wrong-file results
- Generated dependabot npm section now emits a valid directory value (e.g. "/") for a root-level package.json instead of an empty string, and normalizes directory separators to forward slashes, so GitHub no longer rejects the generated dependabot.yml
- Credfeto.DotNet.Repo.Tools.Cmd and Credfeto.DotNet.Repo.Formatter no longer hang on exit on Linux: configuration reload-on-change is disabled so no file watcher is created over the working directory
### Changed
- Rewrote README.md into the required section order, fixed the packages.json/release.json TODO placeholders and the stale Code Cleanup status, documented reduce-dependencies, check-dependencies, and --template-config, and split reference material into a new docs/ folder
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
- Formatter cleanup no longer aborts the whole batch when one file fails to process (e.g. a duplicate MSBuild property); other files still get processed and the run reports an error. A missing explicit input path is now detected upfront and reported before any file is touched
- Cleanup: redundant SuppressMessage attribute removal now correctly detects attributes wrapped across multiple lines by CSharpier formatting, instead of silently skipping almost all of them
- XML doc comments are now actually removed by cscleanup and the bulk clean-up, instead of being passed through unchanged
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.13
- Dependencies - Updated Meziantou.Analyzer to 3.0.284

## [1.5.15] - 2026-09-20
### Fixed
- Framework SDK selection no longer prefers the repository's prerelease SDK over the template's when the repository is on a release-candidate build but the template isn't, and release-candidate builds now compare correctly (e.g. rc.10 is treated as newer than rc.9)
### Changed
- Dependencies - Updated Microsoft.Sbom.Targets to 4.1.12
- Dependencies - Updated Meziantou.Analyzer to 3.0.264
- Dependencies - Updated FunFair.BuildCheck to 474.2.17.2723

## [1.5.14] - 2026-09-18
### Changed
- Dependencies - Updated FunFair.BuildCheck to 474.2.16.2711

## [1.5.13] - 2026-09-17
### Fixed
- Ctrl+C now cleanly cancels a bulk update-packages/formatter run instead of continuing regardless or being torn down non-gracefully mid-operation
- A single repository's failure during update-template/update-packages/code-cleanup/reduce-dependencies/check-dependencies no longer aborts the whole batch run or leaves the process hung; failures are logged and the run continues to the next repository
- Git operations that emit large amounts of diagnostic output (fetch/prune with many ref changes, verbose clone or push) no longer hang the tool
- Git operations no longer break when a file path, branch name, or commit message contains spaces or embedded quotes

## [1.5.12] - 2026-09-16
### Changed
- Dependencies - Updated Credfeto.ChangeLog to 1.10.206.2608
- Dependencies - Updated Meziantou.Analyzer to 3.0.259

## [1.5.11] - 2026-09-14
### Fixed
- Release generation - Pass the changelog language to ExtractReleaseNotesFromFileAsync, required after the Credfeto.ChangeLog 1.10.205.2578 update added a mandatory language parameter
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
- Repo cleanup now normalises PackageReference, ProjectReference, FrameworkReference and DotNetCliToolReference metadata (e.g. Version, PrivateAssets) expressed as a child element into the equivalent attribute form
### Fixed
- MSBuild --nowarn quoting on Linux corrupted the first and last suppressed warning code (e.g. NU1802, NU1904 were never actually suppressed), because DotNetBuild applied shell-style quoting even though the process is launched without a shell
- Git push, commit, branch switch/create and hard-reset commands now throw on a non-zero git exit code instead of logging and continuing as if they had succeeded, preventing bulk dependency/package update runs from silently recording a failed push as complete or hard-resetting the wrong branch
- Skip normalising PackageReference/ProjectReference child-element metadata (e.g. Version) to attributes when duplicate same-named child elements are present, avoiding data loss from silently dropping one of the duplicates
### Changed
- SDK - Updated DotNet SDK to 10.0.401

## [1.5.9] - 2026-09-05
### Fixed
- ReSharper comment-to-attribute conversion corrupting source when comment is inside a method body
- Added missing IncludeAssets to package references and switched test projects from xunit.v3.mtp-v2 to xunit.v3.aot.mtp-v2, fixing the build-pre-release check that was red on main (FunFair.BuildCheck 474.2.11.2561)
- Dependency reducer no longer skips full re-analysis on clean/skipped repos, and no longer marks a repo fully processed if the run aborts partway through
- IDE0022/IDE1006 analyzer errors (expression-bodied method requiring a block body; private const not following ALL_UPPER naming) that were breaking build-pre-release CI on main
- Consumer code migrated to Credfeto.ChangeLog 1.10.200.2469's DI-based service APIs (IChangeLogDetector, IChangeLogUpdater, IChangeLogReader, IChangeLogLanguageFactory), replacing the removed static helper classes; the detector's process-current-directory assumption is scoped per repository since this tool processes many repositories within one process run
- MA0002 analyzer errors (assertion calls missing an explicit StringComparer.Ordinal comparer) introduced by the Meziantou.Analyzer 3.0.177 bump, breaking build-pre-release CI
- Package/release tracking tools no longer compare a Base64 content hash against a git commit SHA when deciding whether a repository's last known build is still good, and the hash is now generated once per repository run instead of once per package, so bulk package updates and release generation stop rebuilding (or re-scanning) every package/repo on every run
- Release generation no longer hangs when the incremented release branch already exists - ReleaseGeneration.GetNextVersion now advances from the current candidate on each retry instead of recomputing from the original version, and the next-release log line reports the version actually being tried
- Publish framework selection now compares target framework versions numerically instead of ordinally, so net10.0 is correctly preferred over net9.0 when a publishable executable multi-targets both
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
- CLI tools (Credfeto.DotNet.Repo.Tools.Cmd, Credfeto.DotNet.Repo.Formatter) now return the correct process exit code on command errors instead of always exiting 0
- dependabot.yml is now created on the first run for a newly onboarded repository, instead of being silently skipped when it does not yet exist
- Standardise UTF-8 encoding (no BOM) across cleanup pipeline writes so reverted files stay byte-identical
- GitRepository.Active now caches the opened LibGit2Sharp repository instance instead of opening (and leaking) a new one on every access
- PropertyGroup reordering/merging no longer moves a property above another same-file property it references, and no longer merges PropertyGroups separated by a conditional group or Import, preventing MSBuild property evaluation order corruption.
### Changed
- SDK - Updated DotNet SDK to 10.0.400

## [1.5.7] - 2026-07-19
### Added
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Formatter
### Fixed
- Fixed HasNonStandardGithubActions comparing a repo's workflows directory against itself instead of the template's, so extra workflows now correctly enable the github-actions Dependabot section
- Ensured csproj files written by CleanUp, Formatter, and Dependency reduction always end with a single trailing newline, using a shared serializer
### Changed
- SDK - Updated DotNet SDK to 10.0.302
- Dropped support for net9.0; all projects now target net10.0 only
- Updated NuGet package dependencies (analyzers, test tooling, CSharpier) and fixed resulting build breakages

## [1.5.6] - 2026-07-11
### Fixed
- Removed the stray blank line generated after `updates:` before the first dependabot ecosystem entry, which failed yamllint

## [1.5.5] - 2026-07-10
### Fixed
- Generate .github/dependabot.yml with a trailing newline so it no longer gets rewritten by pre-commit's end-of-file-fixer on every commit

## [1.5.4] - 2026-07-10
### Added
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Dependencies
### Fixed
- Also check for .razor files when determining if project needs Microsoft.NET.Sdk.Razor SDK
- Removed InternalsVisibleTo usage (banned by new FFS0051 analyzer rule) by making test-exercised internal types public and retiring redundant tests of source-generated JSON serializer contexts
- Made GitCommandLine and GitRepository public in Credfeto.DotNet.Repo.Tools.Git to remove InternalsVisibleTo usage
- Generate .github/dependabot.yml with yamllint-conforming YAML (document-start marker and indented block sequences) so the file no longer fights the linter on every commit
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
- Skip GitRepositoryFactoryTests.CanCloneHttpsAsync in environments without direct GitHub network access
### Changed
- SDK - Updated DotNet SDK to 10.0.301
- Add YAML comments to labeler.yml and labels.yml outputs explaining the file purpose and that the file is generated
- Move labeler.yml and labels.yml YAML document header and trailing newline handling into the builder so ToString() produces the correct output directly

## [1.5.1] - 2026-06-04
### Added
- Add 'never-close' label type to repo configuration
- Unit tests for Credfeto.DotNet.Repo.Tools.Cmd covering all command methods with full coverage
- Added Blocked and Refactor labels to LabelsBuilder with appropriate colours and descriptions
- Unit tests for Credfeto.DotNet.Repo.Tracking with 100% code coverage
- Unit tests for 100% code coverage of Credfeto.DotNet.Repo.Tools.Release
### Fixed
- Fixed spurious GitRepositoryLockedException caused by git background maintenance creating commit-graph lock files in .git/objects/
- Removed erroneous dollar sign from path glob pattern in LabelsBuilder so project paths are generated correctly
### Changed
- Converted standalone benchmarks to benchmark test project using FunFair.Test.Common LoggingTestBase pattern

## [1.5.0] - 2026-05-11
### Added
- Add Bug, Enhancement, Performance, and Security labels to LabelBuilder with appropriate colours and descriptions; fix Changelog Not Required label description; refactor label builder tests to use builder pattern; document labels in README
- Added cscleanup standalone tool for formatting C# source and project files without git operations
### Fixed
- Detect when a file is listed in `cleanup.files` but still exists in the template; this would cause repeated add/remove cycles on every run, so report an error and abort immediately

## [1.4.10] - 2026-04-24
### Added
- AI-Work, Urgent, High, Medium, Low, and On Hold labels for pull request triage and priority tracking.

## [1.4.9] - 2026-04-23
### Fixed
- Corrupting tags in partially maintained files

## [1.4.8] - 2026-04-22
### Added
- Template updater: maintain AI/instruction files and partially-maintained files from template repo with configurable section markers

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
- Moved repo setting load for global.json till after its determined that the repo hasn't got any dotnet files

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