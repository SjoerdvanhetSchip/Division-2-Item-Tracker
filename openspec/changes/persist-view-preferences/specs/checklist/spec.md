# Spec Delta

## MODIFIED Requirements

### Requirement: Hide collected

When **Hide collected** is enabled, the page SHALL show only items without a collection timestamp.
The page SHALL remember the user's choice per browser and restore it on the next load, defaulting to
off when nothing is stored. The automatic reveal for a long search SHALL change the checkbox only for
that search and SHALL NOT change the remembered choice.

#### Scenario: Hide collected is on

- **WHEN** the user enables **Hide collected**
- **THEN** the page hides every item whose `CollectedUtc` is set

#### Scenario: Choice survives a reload

- **WHEN** the user enables **Hide collected** and reloads the checklist
- **THEN** the checkbox is still enabled and collected items stay hidden

#### Scenario: Manual change is remembered

- **WHEN** the user unchecks **Hide collected** themselves
- **THEN** a reload starts with the checkbox unchecked

#### Scenario: Search reveal leaves the remembered choice

- **WHEN** a long search automatically unchecks **Hide collected** and the user then clears the
  search
- **THEN** the checkbox returns to the remembered choice and a reload keeps that choice
