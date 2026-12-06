# updates Specification

## Purpose

Tells the user whether a newer release of the application exists on GitHub, without downloading or
changing the installed files.

## Requirements

### Requirement: Single application version

The application SHALL have one version declared in the project, SHALL show it on the settings page,
and SHALL publish releases whose tag is that version with a `v` prefix (`v1.2.3`).

#### Scenario: Version shown

- **WHEN** the settings page opens
- **THEN** it shows the running application version

#### Scenario: Release tag matches

- **WHEN** version `1.2.3` is built and released
- **THEN** the GitHub release tag is `v1.2.3`

### Requirement: GitHub release check

When the settings page loads, the application SHALL ask the configured GitHub repository for its
latest release, read the tag, and compare it with the running version. It SHALL perform at most one
request per application process and cache the outcome. It SHALL NOT download, install, or modify
anything. The request SHALL send a User-Agent identifying the application.

#### Scenario: Newer release exists

- **WHEN** the running version is `1.0.0` and the latest release tag is `v1.1.0`
- **THEN** the status says an update is available and names version `1.1.0`

#### Scenario: Running the latest release

- **WHEN** the running version equals the latest release tag
- **THEN** the status says the application is up to date

#### Scenario: Running a newer build

- **WHEN** the running version is higher than the latest release tag
- **THEN** the status says the application is up to date

#### Scenario: One request per process

- **WHEN** the settings page is opened more than once in one application process
- **THEN** the GitHub request is made only once and the cached result is shown

### Requirement: Update status presentation

The settings page SHALL show the update status next to the application version: up to date, an
update available with the released version and a link to the release page, or nothing when the
status is unknown. The status SHALL NOT block the page from rendering.

#### Scenario: Update available

- **WHEN** a newer release is found
- **THEN** the page shows its version and a link to the release page

#### Scenario: Up to date

- **WHEN** no newer release is found
- **THEN** the page says the application is up to date

#### Scenario: Page still renders

- **WHEN** the check is slow or fails
- **THEN** the rest of the settings page renders normally

### Requirement: Quiet failure

An unreachable network, a rate limit, an unreadable response, a missing release, or a disabled check
SHALL leave the update status unknown. The application SHALL keep working and SHALL NOT show an
error for the check. A failure SHALL be logged.

#### Scenario: Offline

- **WHEN** GitHub cannot be reached
- **THEN** no update message is shown and the app keeps working

#### Scenario: No releases yet

- **WHEN** the repository has no release
- **THEN** no update message is shown

#### Scenario: Unreadable tag

- **WHEN** the release tag is not a version number
- **THEN** no update message is shown

#### Scenario: Check disabled

- **WHEN** `Updates:Enabled` is false
- **THEN** no request is made and no update message is shown
