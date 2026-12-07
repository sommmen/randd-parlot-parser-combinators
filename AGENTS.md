# Repository guidance

## Overview

R&D repository for learning parser combinators with Parlot (https://github.com/sebastienros/parlot). It holds runnable .NET 10 file-based samples (one `.cs` file each, no `.csproj`) and a repo-local Copilot skill describing the Parlot Fluent API.

Every sample pins the same Parlot version in its `#:package` line; change all thirteen together.

## Project structure

- `samples/` - `01-...` to `13-*.cs`, each runnable with `dotnet .\samples\<file>.cs`; dependencies are inline `#:package Parlot@<version>` directives. `samples/README.md` explains the order, run commands and extension ideas. `samples/grammars/` holds an EBNF reference for each of the larger samples (JSON, PHP serialize, a Julia subset).
- `gutenberg-parser/` - xUnit v3 project (`GutenbergParser.slnx`, `dotnet test --solution GutenbergParser.slnx`) with a WordPress Gutenberg block parser, moved from opg-platform. It has its own `global.json` (SDK pin), `Directory.Build.props` (shared properties, warnings as errors, artifacts output to the git-ignored `.a/` folder; delete `.a` for a clean build), `Directory.Packages.props` (Central Package Management) and `nuget.config`.
- `.agents/skills/parlot/` - project skill (`SKILL.md`, `references/parsers-reference.md`) for working with Parlot.
- `.agents/chats/` - saved transcript used to create that skill.
- `DEVELOPMENT.md` - setup, build and test commands, and the branch ruleset.
- `.github/workflows/` - `ci.yml` (builds and tests `gutenberg-parser`; its `ci` rollup of the `build` and `review-threads` jobs is the single required check), `ci-review-threads.yml` and `review-threads-rerun.yml` (review-thread gate), `pr-title-lint.yml` (Conventional Commits PR titles) and `renovate.yml` (self-hosted Renovate).
- `.github/rulesets/main.json` - the source of truth for the live `main` branch ruleset; update it as described in `DEVELOPMENT.md`.
- `renovate.json` / `renovate-config.json` / `docs/Renovate/Renovate.md` - dependency update rules, runner config and docs.
- The only project file is `gutenberg-parser/GutenbergParser.csproj`.

## Commit conventions

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for
every commit message and pull request title: `<type>[optional scope]: <description>`.
Types: `build`, `chore`, `ci`, `docs`, `feat`, `fix`, `perf`, `refactor`,
`revert`, `style`, `test`. Mark a breaking change with `!` after the type or
scope, or a `BREAKING CHANGE:` footer.

<!-- comment-policy:begin - managed by the comment-policy skill, edit it there -->

## Code comments

Default to writing no comment. A comment has to earn its place; most of the
time its absence is the correct outcome. Well-named identifiers and small
functions already carry the *what*, so a comment is only worth its maintenance
cost when it carries a *why* that the code genuinely cannot.

Write a comment only when the reason behind the code is non-obvious and a
competent reader could otherwise break it:

- A hidden external constraint, such as an API that rejects a correctly-cased
  header.
- A subtle ordering requirement or invariant that nothing in the signature
  implies.
- A deliberate workaround for a specific bug, platform quirk, or spec defect.
  Name the thing being worked around.
- Behaviour that would read as a mistake to someone who does not know the
  constraint.

Keep it to one line, two at the absolute most. Never a paragraph, never a
multi-line banner.

Do not write:

- Restatements of what the code already says (`// increment the counter`).
- Change narration or history (`// added for bug 123`, `// was previously
  Foo`). That belongs in the commit message and rots in the source.
- Section headers inside a function body (`// --- validation ---`). A function
  that needs signposting needs splitting.
- Restatements of a type annotation or signature.
- `TODO` or `FIXME` markers with no tracked issue and no owner. Fix it or file
  it.
- Commented-out code. Delete it; version control remembers.

Doc comments on public API surfaces (XML docs, JSDoc, docstrings) are a
separate concern, and this rule does not suppress them where the language or
project convention expects them. The same discipline applies to their bodies.

When editing existing code, redundant comments adjacent to the change are fair
game to delete. Do not turn that into a comment-stripping sweep of files the
change does not touch.

An explicit request for more comments overrides all of the above.

<!-- comment-policy:end -->
