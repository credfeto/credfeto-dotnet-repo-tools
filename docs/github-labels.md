# GitHub Labels Reference

The `update-template` command generates two GitHub configuration files for each managed repository (when `gitHub.labels.generate` is enabled in `template.json`, see [Configuration Reference](configuration.md)):

* **`labels.yml`**: defines all labels (name, colour, description) used in the repository
* **`labeler.yml`**: maps file path patterns to labels so pull requests are labelled automatically

`labeler.yml` uses the `changed-files` layout that `actions/labeler` v5 and later needs. A label is added when at least one changed file matches one of its patterns. Where a label has excluded paths, one file has to match a pattern and none of the exclusions: `Config Change` is added for any `src/**/*.json` file other than `src/global.json`, so a pull request that changes only `src/global.json` does not get it, while one that also changes another JSON file does.

## Static labels

These labels are applied to every managed repository regardless of content. This table mirrors the generated source of truth in [`.github/labels.yml`](../.github/labels.yml); update that file (via `LabelsBuilder`) first, then keep this table in sync:

| Label | Colour | Description |
| ----- | ------ | ----------- |
| `.NET update` | `a870c9` | Update to .net global.json |
| `AI-Work` | `ffa500` | Work for an AI Agent |
| `auto-pr` | `0000aa` | Pull request created automatically |
| `Blocked` | `d93f0b` | Blocked on external action |
| `Bug` | `d73a4a` | Generic bug fix |
| `C#` | `db6baa` | C# Source Files |
| `C# Project` | `db6baa` | C# Project Files |
| `C# Solution` | `db6baa` | C# Solutions |
| `Change Log` | `53fcd4` | Changelog tracking file |
| `Changelog Not Required` | `08f5f8` | No changelog entry required for this pull request |
| `Config Change` | `d8bb50` | Configuration files changes |
| `dependencies` | `0366d6` | Updates to dependencies |
| `DO NOT MERGE` | `ff0000` | This pull request should not be merged yet |
| `docker` | `db6baa` | Docker updates |
| `DotNet` | `db6baa` | Dotnet package updates |
| `Editorconfig` | `00dead` | Editor config file change |
| `Enhancement` | `a2eeef` | Enhancement to project |
| `github-actions` | `e09cf4` | Github actions workflow files |
| `High` | `ffa500` | High Priority |
| `Low` | `cc8899` | Low Priority |
| `Markdown` | `5319e7` | Markdown files |
| `Medium` | `ffff00` | Medium Priority |
| `Migration Script` | `b680e5` | SQL Migration scripts |
| `never-close` | `1d76db` | This issue should never be closed; it is a permanent tracking issue |
| `no-pr-activity` | `ffff00` | Pull Request has had no activity for a long time |
| `npm` | `e99695` | npm package update |
| `On Hold` | `ff0000` | Do not work on this |
| `Performance` | `0075ca` | Performance enhancement or issue |
| `Powershell` | `23bc12` | Powershell Source Files |
| `python` | `23bc12` | Python Source Files |
| `Read Me` | `5319e7` | Repository readme file |
| `Refactor` | `30027a` | Code refactoring |
| `Security` | `ee0701` | Security issue, e.g. use of insecure packages, or security fix |
| `Setup` | `5319e7` | Setup instructions |
| `Solidity` | `413cd1` | Solidity Source Files |
| `SQL` | `413cd1` | SQL Source Files |
| `Static Code Analysis Rules` | `00dead` | Ruleset for static code analysis files |
| `submodule` | `23bc12` | Git SubModule |
| `Tech Debt` | `30027a` | Technical debt |
| `Unit Tests` | `0e8a16` | Unit test and integration test projects |
| `Urgent` | `ff0000` | Urgent Priority |

### Renaming a label

GitHub label names ignore case, but the label sync does not. When you change only the case of a label's name, set `PreviousName` on its `LabelsBuilder` entry. `labels.yml` then has a `from_name` for that label, so the sync renames it in place. Without it, the sync deletes the old label, which removes it from existing issues and pull requests. `DotNet`, which was `dotnet`, is renamed this way.

## Dynamic labels (per project)

For each `.csproj` found in the repository, a label is created named after the project (dots and spaces replaced with hyphens, lowercased). Projects whose names give the same label, such as `Foo.Bar` and `Foo-Bar`, share one label.

GitHub limits label names to 50 characters. A longer name loses whole words from the start until it fits: `Credfeto.DotNet.Repo.Tools.TemplateUpdate.Interfaces` uses the label `dotnet-repo-tools-templateupdate-interfaces`. If the last word alone is too long, it is cut to 50 characters. GitHub also limits descriptions to 100 characters, so where the project name would make the description too long, the label name is used in it instead.

If that name matches a static label, ignoring case, no label is created for the project and the static label keeps its name, colour and description:

* If the static label has file patterns, it also covers the project's files: a project called `Docker` uses the `docker` label.
* If the static label has no file patterns, the project gets no automatic label. Most of these labels give a status, a priority or a type of work, such as `Blocked`, `Urgent` or `Security`, so adding one to every pull request that changes the project would be wrong. `submodule` has no file patterns either, so a project called `SubModule` gets no automatic label.

The colour indicates the project type:

| Pattern | Colour | Meaning |
| ------- | ------ | ------- |
| `*.Tests` / `*.Tests.*` | `0e8a16` | Test project |
| `*.Mocks` | `0e8a16` | Mock/test-helper project |
| Everything else | `96f7d2` | Production source project |
