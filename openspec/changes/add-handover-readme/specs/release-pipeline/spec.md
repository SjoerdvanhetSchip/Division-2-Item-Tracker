# Spec Delta

## MODIFIED Requirements

### Requirement: Release package

The workflow SHALL publish with the `win-x64` profile and attach a zip of the publish folder to the
GitHub release for the tag. The zip SHALL contain the executable, `wwwroot`, `appsettings.json`, and
the hand-over guide.

#### Scenario: Package attached

- **WHEN** the workflow completes for `v1.0.0`
- **THEN** the `v1.0.0` release has a zip asset containing the executable, `wwwroot`, `appsettings.json`, and the hand-over guide

## ADDED Requirements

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
