# Renovate

Dependency updates for the `#:package` pins in `samples/**/*.cs` (currently
`Parlot`) are proposed by a self-hosted Renovate run. Config:
[renovate.json](../../renovate.json) (manager and rules) and
[renovate-config.json](../../renovate-config.json) (runner config, passed via
`configurationFile:`). Workflow: [renovate.yml](../../.github/workflows/renovate.yml).

## How pins are tracked

A custom regex manager matches lines like:

```csharp
#:package Parlot@1.5.7
```

and proposes NuGet version bumps for them. All samples pin the same Parlot
version, so update every file in the same PR and keep the versions identical.

## Authentication

Renovate runs as a GitHub App. The workflow mints a short-lived installation token with `actions/create-github-app-token` and passes it to the Renovate action as `token:`. Unlike `GITHUB_TOKEN`, an App token lets Renovate-triggered workflow runs start. It needs:

- `RENOVATE_APP_CLIENT_ID` - Actions **variable** holding the App's client ID.
- `RENOVATE_APP_PRIVATE_KEY` - Actions **secret** holding the App's private key.

The workflow itself only needs `contents: read` and `packages: read`. `renovate-config.json` sets `ignorePrAuthor` so Renovate still recognises its own PRs when the author is the App.

## Workflow triggers

The workflow runs on a daily cron, on `workflow_dispatch`, and on pushes to
`main` that touch `renovate.json`, `renovate-config.json`, the workflow itself,
`gutenberg-parser/Directory.Packages.props` or `samples/*.cs`, so config edits
and dependency merges take effect without waiting for the next cron. Runs queue
(`concurrency` group `renovate`, no cancellation) because Renovate mutates
branches.

## Validating the config

```powershell
npx --yes --package renovate -- renovate-config-validator renovate.json renovate-config.json
```
