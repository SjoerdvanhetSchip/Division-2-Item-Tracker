# Spec Delta

## ADDED Requirements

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
