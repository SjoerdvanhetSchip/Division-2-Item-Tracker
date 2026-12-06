# Design

## Context

See `proposal.md` - Why. The repository has no CI today. Publishing is local: the `win-x64` profile
produces the package, `<Version>` in the csproj is the running version, and the app's update check
reads the latest GitHub release tag. The workflow therefore has to produce exactly what a manual
release produces, and the tag has to agree with the version the app reports.

## Goals / Non-Goals

**Goals:**

- One trigger (a version tag) and one outcome (a release with the package).
- Refuse to release a tag that disagrees with the project version or a tree that fails its tests.
- No stored secrets and no new third-party dependency where a built-in tool works.

**Non-Goals:**

- Building or testing every push or pull request.
- Code signing, notarization, or store submission.
- Multi-platform packages; the app is Windows-only for now.
- Auto-update inside the app; it only reports a newer release.

## Decisions

### Tag push is the only trigger

The tag records the intent to release, and the version check makes a mistyped tag fail early. A
branch trigger would release on every merge, and a manual trigger would have to supply the tag
anyway. `v*` with a version check covers the one valid shape.

### One job, verify then publish

The workflow runs on `windows-latest` with `actions/setup-dotnet` on `10.0.x`, matching the local
SDK family and the Windows publish target. It restores, builds, and tests the solution before the
publish step, so a red suite leaves no release. Splitting verify and release into two jobs was
rejected as unnecessary for a single small solution; the ordering already gives the guarantee.

### Version check reads the project, not a copy

The step reads `<Version>` from the csproj (or asks MSBuild for it) and compares `v$version` with
`$env:GITHUB_REF_NAME`. No second version file exists to drift.

### `gh` CLI for the release, with an idempotent update

The runner has GitHub CLI preinstalled, so the workflow needs no third-party release action. It
creates the release when absent and uploads with `--clobber` when present, which makes a re-run
replace the asset. The alternative action (`softprops/action-gh-release`) would work too, but adds an
external dependency for a few lines of script.

### Least privilege

The workflow declares `permissions: contents: write` at the job level; nothing else is needed and no
secret is stored. A `concurrency` group keyed on the tag keeps two runs for the same tag from
uploading at once.

## Risks / Trade-offs

- **A tag can be pushed for a broken commit** → the version check and the test gate run before the
  release step, so nothing is attached.
- **The runner image changes GitHub CLI or .NET patch versions** → `setup-dotnet` pins the major/minor
  and `gh` is stable enough; the profile names the runtime.
- **A failed run leaves a tag without a release** → fix the commit, delete the tag, and push it
  again; or re-run the workflow, which replaces the asset.
- **Release notes** → generated from commits by `gh release create --generate-notes`; a user can edit
  them on GitHub afterwards.
