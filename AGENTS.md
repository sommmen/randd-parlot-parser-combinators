# Repository guidance

## Overview

R&D repository for learning parser combinators with Parlot (https://github.com/sebastienros/parlot). It holds runnable .NET 10 file-based samples (one `.cs` file each, no `.csproj`) and a repo-local Copilot skill describing the Parlot Fluent API.

Every sample pins the same Parlot version in its `#:package` line; change all eight together.

## Project structure

- `samples/` - `01-...` to `08-*.cs`, each runnable with `dotnet .\samples\<file>.cs`; dependencies are inline `#:package Parlot@<version>` directives. `samples/README.md` explains the order, run commands and extension ideas.
- `gutenberg-parser/` - xUnit v3 project (`dotnet test`) with a WordPress Gutenberg block parser, moved from opg-platform. Parlot is pinned to 1.4.2 there.
- `.agents/skills/parlot/` - project skill (`SKILL.md`, `references/parsers-reference.md`) for working with Parlot.
- `.agents/chats/` - saved transcript used to create that skill.
- `DEVELOPMENT.md` - open work.
- The only project file is `gutenberg-parser/GutenbergParser.csproj`; there is no CI.

## Commit conventions

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for
every commit message and pull request title:

```
<type>[optional scope]: <description>

[optional body]

[optional footer(s)]
```

- `type` — one of `feat`, `fix`, `chore`, `docs`, `refactor`, `test`, `build`,
  `ci`, `perf`, `style`
- `scope` — optional; the module, package, or area the change touches
- `description` — a short, imperative summary of the change

Examples:

- `feat(auth): add refresh token rotation`
- `fix(api): handle null response from upstream service`
- `chore(deps): bump dependency versions`
