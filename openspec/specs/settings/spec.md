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
