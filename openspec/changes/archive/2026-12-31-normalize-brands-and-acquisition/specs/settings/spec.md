# Spec Delta

## ADDED Requirements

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
