# Development

How to set up, run and contribute to randd-parlot-parser-combinators. Open work is tracked in this repository's [GitHub issues](https://github.com/sommmen/randd-parlot-parser-combinators/issues).

## Prerequisites

- .NET SDK 10.0.404 or a later 10.0 feature band for `gutenberg-parser/`
  (pinned in `gutenberg-parser/global.json`).
- .NET 10 SDK for the file-based samples in `samples/`.

## Setup

```powershell
git clone https://github.com/sommmen/randd-parlot-parser-combinators.git
cd randd-parlot-parser-combinators
```

## Build and test

```powershell
# Samples (each is a single file)
dotnet .\samples\01-terms-vs-literals.cs

# Gutenberg parser
cd gutenberg-parser
dotnet restore GutenbergParser.slnx
dotnet build GutenbergParser.slnx --no-restore
dotnet test --solution GutenbergParser.slnx --no-build --no-restore
```

Build output goes to the git-ignored `gutenberg-parser/.a/` folder; delete it
for a clean build. Package versions live in
`gutenberg-parser/Directory.Packages.props`.

`ci` (`.github/workflows/ci.yml`) runs the same restore, build and test steps
on every pull request and push to `main`. Lint workflows locally with
`actionlint`.

## Test layout

The single project `gutenberg-parser/GutenbergParser.csproj` holds the parser and
its xUnit v3 tests. They are all fast, in-memory unit tests. This is deliberate
for an unpublished R&D repository (`PAR-RND` in [INTENT.md](INTENT.md)): nothing
is packed or published, so test code cannot leak into a shipped library. Split
into a `GutenbergParser.Tests.Unit` project plus `.slnf` files only if the
parser is ever published as a package or an integration test appears.

## Environment

Parlot pins in `samples/*.cs` are updated by Renovate; see
[docs/Renovate/Renovate.md](docs/Renovate/Renovate.md). It authenticates as a
GitHub App: the workflow needs the `RENOVATE_APP_CLIENT_ID` Actions variable and
the `RENOVATE_APP_PRIVATE_KEY` Actions secret.

## Branch ruleset

[.github/rulesets/main.json](.github/rulesets/main.json) is the source of truth
for the live `main` ruleset: no deletion, no force pushes, pull requests only,
squash merges only, every review thread resolved, and `ci` as the only required
status check. Edit the file in a pull request, then update the live ruleset in
place (look up its id with `ghx api repos/sommmen/randd-parlot-parser-combinators/rulesets`):

```powershell
ghx api -X PUT repos/sommmen/randd-parlot-parser-combinators/rulesets/<id> --input .github/rulesets/main.json
```

Use `-X POST` on `.../rulesets` only when no ruleset exists yet.

`ci` is a rollup of the `build` and `review-threads` jobs. Never require
`review-threads` on its own.

## Contributing

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for
every commit message and pull request title; `pr-title-lint.yml` checks the PR
title. Open an issue before starting substantial work.

A review thread is resolved only after a reply that names the fix commit or says why the
suggestion was declined; then resolve it. `review-threads` fails `ci` while a thread is
unresolved, and `review-threads-rerun.yml` re-runs it after a review or review comment.
