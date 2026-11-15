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

## Secrets

- `RENOVATE_TOKEN` — a PAT passed to the Renovate action via `env`. It must be
  set as a repository secret before the workflow can run. A PAT (not
  `GITHUB_TOKEN`) lets Renovate-triggered workflow runs start.

## Workflow triggers

The workflow runs on a daily cron, on `workflow_dispatch`, and on pushes to
`main` that touch `renovate.json`, `renovate-config.json` or the workflow
itself, so config edits take effect without waiting for the next cron.

## Validating the config

```powershell
npx --yes --package renovate -- renovate-config-validator renovate.json
```

## Troubleshooting

- `platform-unknown-error` at initRepo: the workflow `permissions:` block is
  missing `issues: write`. Renovate's repo-init query reads the dependency
  dashboard issue, and GitHub rejects the whole query without it.
- `integration-unauthorized` after branches are pushed: `statuses: write` is
  missing.
