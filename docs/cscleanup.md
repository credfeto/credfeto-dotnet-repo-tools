# cscleanup: Standalone C# Formatter

`cscleanup` is a standalone dotnet tool that formats C# source files (`.cs`) and project files (`.csproj`) without requiring a git repository or making any commits. It is suitable for use as a pre-commit hook or in CI pipelines.

## Usage

```text
cscleanup [--remove-suppressions] [--build-root <path>] <inputs...>
cscleanup --self-test
```

| Argument / Option | Required | Description |
| --- | --- | --- |
| `inputs` | Yes (except with `--self-test`) | One or more files, glob patterns, or folders to process |
| `--self-test` | No | Check the tool can start, then exit without processing any files |
| `--remove-suppressions` | No | Remove redundant `[SuppressMessage]` attributes (requires `--build-root`) |
| `--build-root <path>` | Conditional | Root directory used for `dotnet build` when `--remove-suppressions` is enabled |

## Self-test

`cscleanup --self-test` builds the tool's configuration and services, then exits without touching any repository, file or network. It exits with code `0` when the tool can start. When it cannot start, it writes a one-line reason to stderr and exits with a non-zero code. Use it to check that an installed or packaged copy of the tool works.

## Input resolution

* **File path**: processed directly; must be a `.cs` or `.csproj` file
* **Glob pattern**: expanded relative to the current working directory (e.g. `"src/**/*.cs"`)
* **Directory**: scanned recursively for all `.cs` and `.csproj` files, excluding generated files (paths containing `/obj/`, `/generated/`, or `.generated.` in the filename)

Passing any other file type is an error.

An unknown option is an error: the tool exits with code `1` without changing any file. To pass a file whose name starts with `-`, put `--` before it (e.g. `cscleanup -- -Foo.cs`).

## Examples

Format a single file:

```bash
cscleanup src/MyProject/Foo.cs
```

Format all C# files in a folder:

```bash
cscleanup src/MyProject/
```

Format files matching a glob:

```bash
cscleanup "src/**/*.cs"
```

Format multiple inputs at once:

```bash
cscleanup src/MyProject/ src/MyProject.Tests/
```

Remove suppression attributes (requires a successful build to verify each removal is safe):

```bash
cscleanup --remove-suppressions --build-root /path/to/solution src/MyProject/
```

## What it does

For each `.cs` file:

1. Converts Resharper suppression comments to `[SuppressMessage]` attributes
2. Removes XML doc comments
3. Reformats the file using CSharpier
4. Optionally removes redundant `[SuppressMessage]` attributes (only when `--remove-suppressions` and `--build-root` are set)

For each `.csproj` file:

1. Converts reference metadata written as child elements (e.g. `<Version>` inside a `<PackageReference>`) to attributes
2. Reorders `<PropertyGroup>` elements into a canonical order
3. Reorders `<ItemGroup>` includes into a canonical order

## Line endings

Each file keeps the line endings it already has. The tool counts the file's `\r\n` and `\n` line breaks and writes its output using whichever is more common (`\n` on a tie), regardless of any `end_of_line` setting in `.editorconfig`. A file with no line breaks at all keeps whatever the formatter produces. A file that needs no changes is not rewritten.

## Use as a pre-commit hook

Add to `.git/hooks/pre-commit` (or via a hook manager such as [pre-commit][pre-commit]):

```bash
#!/bin/sh
git diff --cached --name-only --diff-filter=ACM | grep -E '\.(cs|csproj)$' | xargs cscleanup
```

[pre-commit]: https://pre-commit.com/
