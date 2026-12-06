# Proposal

## Why

The app is handed over as a portable folder with no installer and no way to tell whether a newer
release exists; the user has to check GitHub by hand. A small update check makes a new release
visible without adding auto-update or an installer.

## What Changes

- Declare one application version in the project (`<Version>` in the csproj), keep showing it on the
  settings page, and mirror it in the GitHub release tag (`v1.2.3`).
- Check the configured GitHub repository's latest release through the GitHub REST API, compare its
  tag with the running version, and cache the result for the process.
- Show the result on the settings page next to the version: up to date, or an update available with
  a link to the release page. The app never downloads or installs anything.
- Fail quietly: an offline machine, a rate limit, an unreadable response, or a repository without
  releases leaves the status unknown and the app fully working.
- Add `Updates:Repository`, `Updates:Enabled`, and `Updates:ApiBaseAddress` configuration, with a
  fake HTTP handler in the tests so nothing touches the network.

Out of scope: downloading, verifying, or installing an update; a notification banner; prerelease or
commit-level comparison; an authenticated GitHub request.

## Capabilities

### New Capabilities

- `updates`: checks GitHub for a newer release of the application and reports it without changing the
  installed files.

### Modified Capabilities

- `settings`: the application-information section also shows whether the app is up to date.

## Impact

- `Division 2 Item Tracker/Division 2 Item Tracker.csproj`: the version property.
- `Division 2 Item Tracker/Models/` and `Services/`: an update status and the GitHub release check,
  plus its options.
- `Division 2 Item Tracker/Pages/Settings.razor` and `Resources/Pages/Settings.resx`: the status line.
- `Division 2 Item Tracker/Program.cs` and `appsettings.json`: service registration and settings.
- `Division 2 Item Tracker/Tests/`: version comparison, status mapping, and failure cases.
- `doc.md`, `README.md`, and the `updates` and `settings` specs.
