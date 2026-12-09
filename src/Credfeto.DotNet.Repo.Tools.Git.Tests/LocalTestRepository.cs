using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using LibGit2Sharp;

namespace Credfeto.DotNet.Repo.Tools.Git.Tests;

// Builds test repositories in-process with LibGit2Sharp: each git process launch costs far more than the
// equivalent library call, and these helpers run for almost every test in the project.
internal static class LocalTestRepository
{
    public const string DefaultBranch = "feature/test";

    private const string USER_NAME = "Test User";
    private const string USER_EMAIL = "test@example.com";

    private static readonly DateTimeOffset CommitTime = new(
        year: 2025,
        month: 1,
        day: 1,
        hour: 0,
        minute: 0,
        second: 0,
        offset: TimeSpan.Zero
    );

    public static async Task CreateAsync(string repoPath, string hooksPath, CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(repoPath);

        string gitDir = Repository.Init(repoPath);

        // Equivalent of git init --initial-branch: HEAD still points at an unborn branch so it can be rewritten.
        await File.WriteAllTextAsync(
            path: Path.Combine(path1: gitDir, path2: "HEAD"),
            contents: $"ref: refs/heads/{DefaultBranch}\n",
            cancellationToken: cancellationToken
        );

        await File.WriteAllTextAsync(
            path: Path.Combine(path1: repoPath, path2: "README.md"),
            contents: "# Test Repo\n",
            cancellationToken: cancellationToken
        );

        using Repository repo = new(repoPath);
        ConfigureLocal(repo: repo, hooksPath: hooksPath);
        CommitAll(repo: repo, message: "Initial commit");
    }

    public static void Configure(string repoPath, string hooksPath)
    {
        using Repository repo = new(repoPath);
        ConfigureLocal(repo: repo, hooksPath: hooksPath);
    }

    public static void CommitAll(Repository repo, string message)
    {
        Commands.Stage(repository: repo, path: "*");

        Signature signature = new(name: USER_NAME, email: USER_EMAIL, when: CommitTime);
        repo.Commit(message: message + "\n", author: signature, committer: signature);
    }

    private static void ConfigureLocal(Repository repo, string hooksPath)
    {
        Directory.CreateDirectory(hooksPath);

        repo.Config.Set(key: "core.hooksPath", value: hooksPath, level: ConfigurationLevel.Local);
        repo.Config.Set(key: "user.email", value: USER_EMAIL, level: ConfigurationLevel.Local);
        repo.Config.Set(key: "user.name", value: USER_NAME, level: ConfigurationLevel.Local);
        repo.Config.Set(key: "commit.gpgsign", value: false, level: ConfigurationLevel.Local);
    }
}
