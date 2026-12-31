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

The settings page SHALL offer a **Manage acquisition sources** button opening a popup with three
listboxes and move controls between them: **Always available** for sources the user excludes from
candidate selection, **Possible hidden** for the remaining catalog source titles, and **Hidden** for
sources filtered out of the checklist. A source SHALL appear in exactly one listbox, and moving it
SHALL remove it from the list it left. The hidden and always-available sets SHALL be stored per
browser and applied on load; the possible-hidden set SHALL be derived from the current catalog
titles minus those two stored sets.

#### Scenario: Hide a source

- **WHEN** the user moves a source to the Hidden listbox and saves
- **THEN** it is removed from the Possible hidden listbox, stored per browser, and its items are hidden on the checklist

#### Scenario: Unhide a source

- **WHEN** the user moves a title back to the Possible hidden listbox and saves
- **THEN** it leaves the hidden set and its items become visible again on the checklist

#### Scenario: Exclude an always-available source

- **WHEN** the user moves a source to the Always available listbox and saves
- **THEN** it no longer appears in the Possible hidden listbox, but its items remain visible

#### Scenario: Source returns or disappears from the catalog

- **WHEN** a stored title is absent from the current catalog
- **THEN** its state is kept so a returning source restores its old state without cluttering the lists

#### Scenario: Unreadable preference

- **WHEN** the stored preference is missing or unreadable
- **THEN** no source is hidden and no source is marked always available

### Requirement: Readable acquisition source lists

The acquisition-source popup SHALL give long source titles room to read: a wide modal, wide
listboxes with horizontal scrolling, and the full title available as a tooltip on every option.
Moving sources and staged Save/Cancel behavior SHALL remain unchanged.

#### Scenario: Long source title

- **WHEN** a source title is longer than a listbox's visible width
- **THEN** it is readable by scrolling or hovering for the full title, without clipping it invisibly

#### Scenario: Theme and narrow window

- **WHEN** the popup is shown on a narrow window or in the dark theme
- **THEN** the listboxes remain readable and do not overflow the page
