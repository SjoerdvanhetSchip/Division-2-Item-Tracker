# Proposal

## Why

Publishing is a manual sequence: publish, zip, tag, and upload the zip to a release. One skipped step
means a release without a package, and a mistyped tag means the in-app update check compares against
the wrong version. A GitHub Actions workflow makes a pushed tag the single trigger and always
attaches the matching package.

## What Changes

- Add a GitHub Actions release workflow triggered by a pushed `v*` tag (Windows runner, .NET 10).
- The workflow verifies that the tag equals `v` plus the csproj `<Version>`, then builds and runs the
  full test suite before anything is published.
- It publishes with the `win-x64` profile, zips the publish folder, and creates or updates the GitHub
  release for that tag with the zip attached, using only the built-in `GITHUB_TOKEN` with
  `contents: write`.
- A failing check or test creates no release; re-running a tag updates the existing release asset.
- Update the documentation that currently says the repository has no CI: a release pipeline exists,
  while a push still does not build or test by itself.

Out of scope: a build/test workflow for every push or pull request, code signing, auto-update in the
app, store publishing, and non-Windows packages.

## Capabilities

### New Capabilities

- `release-pipeline`: a tag-driven workflow that verifies, packages, and attaches the Windows build to
  a GitHub release.

### Modified Capabilities

None.

## Impact

- `.github/workflows/release.yml`: the new workflow.
- `README.md`, `doc.md`, and `AGENTS.md`: replace the "no CI" statements and describe the release flow.
- No application code changes; the publish profile and the version property are reused as they are.
