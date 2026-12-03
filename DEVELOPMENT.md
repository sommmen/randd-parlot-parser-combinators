# Development

How to set up, run and contribute to randd-parlot-parser-combinators. The
`## Todo` section below is the existing backlog; new work belongs in this
repository's GitHub issues.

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

## Environment

Parlot pins in `samples/*.cs` are updated by Renovate; see
[docs/Renovate/Renovate.md](docs/Renovate/Renovate.md). It needs a
`RENOVATE_TOKEN` repository secret (a personal access token) before the
workflow can run.

## Branch ruleset

The intended `main` ruleset is committed as
[.github/rulesets/main.json](.github/rulesets/main.json): pull requests only,
squash merges only, and `ci` as the only required status check. This
repository's plan cannot enforce rulesets on a private repository, so the file
is not applied automatically. To apply it once the plan supports it:

```powershell
gh api -X POST repos/sommmen/randd-parlot-parser-combinators/rulesets --input .github/rulesets/main.json
```

## Contributing

Use [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) for
every commit message and pull request title; `pr-title-lint.yml` checks the PR
title. Open an issue before starting substantial work.
## Todo

- [ ] Brainfuck parser (hello world) 'sample' for fun
- [ ] Add bigger parser samples: json, Gutenberg wp, the wp serialization format (replaces https://github.com/StringEpsilon/PhpSerializerNET), julia
  - [ ] For each of these, define a grammar file in some standardized format to have an easy reference.
- [ ] Basecontroller/filtering sample?
- [x] Move the Gutenberg parser from opg-platform `feature/gutenberg-parser` into `gutenberg-parser/`
  - [x] Also see the grammar file/docs at https://developer.wordpress.org/block-editor/reference-guides/packages/packages-block-serialization-spec-parser/ (gaps are listed in `gutenberg-parser/README.md`)
- [x] Gutenberg parser: bound block attributes to a JSON object instead of "anything before `-->`"
- [ ] Gutenberg parser: nested blocks
- [ ] Gutenberg parser: port to Parlot 1.5 ([#4](https://github.com/sommmen/randd-parlot-parser-combinators/issues/4))
