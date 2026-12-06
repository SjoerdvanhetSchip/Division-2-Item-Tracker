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
GitHub release for the tag. The zip SHALL contain the executable, `wwwroot`, `appsettings.json`, and
the hand-over guide.

#### Scenario: Package attached

- **WHEN** the workflow completes for `v1.0.0`
- **THEN** the `v1.0.0` release has a zip asset containing the executable, `wwwroot`, `appsettings.json`, and the hand-over guide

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

### Requirement: Hand-over guide

The package SHALL include a plain-text guide for a non-technical recipient. It SHALL state what the
app is, the Windows version needed, where to unzip it, how to start it, what a Windows safety warning
means, that no administrator rights are needed, the address to open, how to stop it, where the data
lives, how to back it up or reset it, how updates work, and what to try when something fails.

#### Scenario: Recipient starts from scratch

- **WHEN** a non-technical user unzips the package
- **THEN** the guide explains unzipping to a normal folder, starting the executable, the Windows warning, and the browser address

#### Scenario: Data and backup

- **WHEN** the user wants to keep or reset their collection
- **THEN** the guide names the data file and explains copying it for a backup or deleting it to reset

#### Scenario: Updating

- **WHEN** a newer release is available
- **THEN** the guide explains how to get it and that replacing the app folder keeps the collection

#### Scenario: No administrator rights

- **WHEN** the user is unsure about a permission prompt
- **THEN** the guide says no administrator rights are needed and to use a normal user folder

#### Scenario: Something goes wrong

- **WHEN** the app does not open or the browser address does not load
- **THEN** the guide lists the common causes (the app window is closed, the port is in use, antivirus) and what to try

### Requirement: Guide is versioned and shipped

The guide SHALL live in the repository as `HANDOVER.txt`, SHALL be copied into the publish output as
`README.txt` by the project, and SHALL be linked from the repository README.

#### Scenario: Publish contains the guide

- **WHEN** the project is published with the `win-x64` profile
- **THEN** `README.txt` is in the publish folder next to the executable

### Requirement: Visitor README

The repository `README.md` SHALL be the entry point for a visitor: what the app is, a short notice on
where to download it, and links to the hand-over guide and the developer guide. The run, build,
test, publish, layout, and planning instructions SHALL live in `DEVELOPING.md`, linked from the
README.

#### Scenario: Visitor sees how to get the app

- **WHEN** someone opens the repository README
- **THEN** it says where to download the app and links the hand-over guide

#### Scenario: Developer instructions are separate

- **WHEN** a developer opens the README
- **THEN** the run, build, test, publish, and layout instructions are in `DEVELOPING.md`, linked from the README
