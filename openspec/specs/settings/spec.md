# settings Specification

## Purpose

Gives the application one page where the user can see what the app is doing and change the
preferences that affect their experience, with each preference kept per browser.

## Requirements

### Requirement: Settings page

The application SHALL serve a settings page from its own route and link it from the navigation
menu. The page SHALL group application information and user preferences into separate labelled
sections.

#### Scenario: Open settings

- **WHEN** the user opens the settings route
- **THEN** the page shows an application-information section and a preferences section

#### Scenario: Reach settings from the menu

- **WHEN** the user opens the navigation menu
- **THEN** it offers a link to the settings page

### Requirement: Application information

The settings page SHALL show the running application version, the catalog item count, the last
successful catalog sync time, and the configured source address. A catalog that has never synced
SHALL be shown as such instead of an empty timestamp. Next to the version it SHALL show the update
status when it is known: up to date, or an update available with a link to the release.

#### Scenario: Synced catalog

- **WHEN** a successful sync is recorded
- **THEN** the page shows the item count, the sync time, and the source address

#### Scenario: Never synced

- **WHEN** no successful sync is recorded
- **THEN** the page states that the catalog has not synced instead of showing a blank time

#### Scenario: Update status shown

- **WHEN** the update check finds a newer release
- **THEN** the page shows it next to the version with a link to the release

### Requirement: Preference persistence

The application SHALL persist every user preference per browser and SHALL apply stored preferences
on page load. A preference change SHALL save immediately and take effect without a manual reload.
An absent or unreadable stored value SHALL fall back to that preference's default.

#### Scenario: Change a preference

- **WHEN** the user changes a preference on the settings page
- **THEN** the new value is stored and applied immediately

#### Scenario: Reload after a change

- **WHEN** the user reloads the application after changing a preference
- **THEN** the stored value is applied and shown on the settings page

#### Scenario: Unreadable stored value

- **WHEN** a stored preference cannot be read
- **THEN** the application uses the preference's default and keeps working

### Requirement: Preference application scope

A stored preference SHALL apply to every page in the same browser without the user repeating the
choice, and SHALL NOT modify catalog, collection, or gear-mod data.

#### Scenario: Preference on another page

- **WHEN** the user sets a preference and opens a different page
- **THEN** that page follows the stored preference

#### Scenario: Data untouched

- **WHEN** the user changes any preference
- **THEN** stored items, collection timestamps, and gear-mod targets and copies are unchanged

### Requirement: Update status styling

The settings page SHALL show the update status visually separated from the version text. It SHALL
use the palette's success color when the application is up to date and the palette's attention color
when an update is available, readable in both the light and the dark theme. The status text SHALL
remain the primary cue, so the color only reinforces it.

#### Scenario: Up to date

- **WHEN** the update check reports the application is up to date
- **THEN** the status is separated from the version and shown in the success color

#### Scenario: Update available

- **WHEN** the update check reports a newer release
- **THEN** the status is separated from the version and shown in the attention color, with the release link

#### Scenario: Both themes

- **WHEN** the theme switches while the status is shown
- **THEN** the status uses that theme's palette and stays readable

#### Scenario: Color is not the only cue

- **WHEN** the status is shown without color, for example in monochrome
- **THEN** its text still states whether an update exists

### Requirement: Hidden acquisition sources

The settings page SHALL offer a preference for hiding items by acquisition source, with two
listboxes: all distinct acquisition source titles from the catalog on the left and the hidden ones on
the right, with controls to move titles between them. The hidden set SHALL be stored per browser and
applied on load.

#### Scenario: Hide a source

- **WHEN** the user moves a source title to the hidden listbox
- **THEN** it is stored per browser and, on reload, appears in the hidden listbox

#### Scenario: Unhide a source

- **WHEN** the user moves a title back to the all listbox
- **THEN** it leaves the hidden set and its items become visible again on the checklist

#### Scenario: Unreadable preference

- **WHEN** the stored preference is missing or unreadable
- **THEN** no source is hidden
