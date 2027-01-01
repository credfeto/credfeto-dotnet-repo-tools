namespace Credfeto.DotNet.Repo.Tools.Build.Integration.Tests.Helpers;

internal static class Fixtures
{
    public const string EmptyMsBuildProject = "<Project />\n";

    public const string ProjectFileName = "Fixture.csproj";

    public const string SourceFileName = "Calculator.cs";

    public const string RuleSetFileName = "CodeAnalysis.ruleset";

    public const string RuleSetSnapshotFileName = "CodeAnalysis.ruleset.snapshot";

    public const string ReleaseRuleSettingsFileName = "release.rule-settings.json";

    public const string RuleSetAnalyzerId = "Microsoft.CodeAnalysis.CSharp";

    public const string RuleSetRuleId = "CS0168";

    public const string RuleSetOriginalAction = "Warning";

    public const string RuleSetOverriddenAction = "Error";

    public const string SolutionFileName = "Fixture.slnx";

    public const string GlobalJsonFileName = "global.json";

    public const string StrayProjectFileName = "Stray/Stray.csproj";

    public const string SdkVersion = "11.0.101";

    public const string EmptySolution = "<Solution />\n";

    public const string SolutionWithProject = """
        <Solution>
          <Project Path="Fixture.csproj" />
        </Solution>

        """;

    public const string GlobalJson = """
        {
          "sdk": {
            "version": "11.0.101",
            "rollForward": "latestPatch",
            "allowPrerelease": false
          }
        }

        """;

    public const string Project = """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup>
            <ImplicitUsings>disable</ImplicitUsings>
            <IsPackable>false</IsPackable>
            <IsPublishable>false</IsPublishable>
            <Nullable>enable</Nullable>
            <OutputType>Library</OutputType>
            <TargetFramework>net11.0</TargetFramework>
          </PropertyGroup>
          <Target Name="SnapshotCodeAnalysisRuleSet" BeforeTargets="Build" Condition="Exists('$(MSBuildThisFileDirectory)CodeAnalysis.ruleset')">
            <Copy SourceFiles="$(MSBuildThisFileDirectory)CodeAnalysis.ruleset" DestinationFiles="$(MSBuildThisFileDirectory)CodeAnalysis.ruleset.snapshot" />
          </Target>
        </Project>

        """;

    public const string CompilingSource = """
        namespace Fixture;

        public static class Calculator
        {
            public static int Add(int left, int right)
            {
                return left + right;
            }
        }

        """;

    public const string NonCompilingSource = """
        namespace Fixture;

        public static class Calculator
        {
            public static int Add(int left, int right)
            {
                return left + missing;
            }
        }

        """;

    public const string RuleSet = """
        <?xml version="1.0" encoding="utf-8"?>
        <RuleSet Name="Fixture" Description="Fixture" ToolsVersion="16.0">
          <Rules AnalyzerId="Microsoft.CodeAnalysis.CSharp" RuleNamespace="Microsoft.CodeAnalysis.CSharp">
            <Rule Id="CS0168" Action="Warning" />
          </Rules>
        </RuleSet>

        """;

    public const string ReleaseRuleSettings = """
        [
          {
            "ruleSet": "Microsoft.CodeAnalysis.CSharp",
            "rule": "CS0168",
            "state": "Error",
            "description": "Variable is declared but never used"
          }
        ]

        """;
}
