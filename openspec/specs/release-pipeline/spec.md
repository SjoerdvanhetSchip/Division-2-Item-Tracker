# release-pipeline Specification

## Purpose

Defines how a tagged version becomes a downloadable GitHub release: what triggers it, what must pass
first, and what the release contains.

## Requirements

### Requirement: Tag-triggered release

Pushing a tag named `v<version>` SHALL run the release workflow. The workflow SHALL NOT run for
branch pushes or for other tag shapes.

#### Scenario: Version tag

- **WHEN** the tag `v1.0.0` is pushed
- **THEN** the release workflow runs for that tag

#### Scenario: Branch push

- **WHEN** a commit is pushed to `main` without a tag
- **THEN** the release workflow does not run

#### Scenario: Unrelated tag

- **WHEN** a tag that does not start with `v` is pushed
- **THEN** the release workflow does not run

### Requirement: Tag matches the project version

Before publishing, the workflow SHALL compare the pushed tag with `v` plus the `<Version>` declared
in the web project. A mismatch SHALL fail the run and create no release.

#### Scenario: Matching version

- **WHEN** the csproj declares `1.0.0` and the tag is `v1.0.0`
- **THEN** the workflow continues

#### Scenario: Mismatched version

- **WHEN** the csproj declares `1.1.0` and the tag is `v1.0.0`
- **THEN** the workflow fails with an error naming both values and no release is created

### Requirement: Verified build

The workflow SHALL restore, build, and run the full test suite before publishing. A failed build or
test SHALL stop the run and create no release.

#### Scenario: Tests pass

- **WHEN** the solution builds and every test passes
- **THEN** the workflow proceeds to publish

#### Scenario: Test fails

- **WHEN** any test fails
- **THEN** the workflow stops and no release is created

### Requirement: Release package

The workflow SHALL publish with the `win-x64` profile and attach a zip of the publish folder to the
GitHub release for the tag. The zip SHALL contain the executable, `wwwroot`, and `appsettings.json`.

#### Scenario: Package attached

- **WHEN** the workflow completes for `v1.0.0`
- **THEN** the `v1.0.0` release has a zip asset containing the executable, `wwwroot`, and `appsettings.json`

### Requirement: Repeatable release

Re-running the workflow for a tag that already has a release SHALL replace the asset instead of
failing or creating a second release.

#### Scenario: Re-run

- **WHEN** the workflow runs again for `v1.0.0` after a successful release
- **THEN** the existing release's zip is replaced and no duplicate release is created

### Requirement: Least-privilege credentials

The workflow SHALL use only the built-in `GITHUB_TOKEN` with `contents: write`, and SHALL NOT require
a stored secret.

#### Scenario: No stored secret

- **WHEN** the workflow runs in the repository
- **THEN** it authenticates with the built-in token and needs no repository secret
