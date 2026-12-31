# Spec Delta

## MODIFIED Requirements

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
