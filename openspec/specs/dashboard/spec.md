# dashboard Specification

## Purpose

Defines the `/` home page: the collection summary per rarity and category, the gear-mod summary, the
last sync status, and the entry points to the checklist and the gear-mod tracker.

## Requirements

### Requirement: Summary cards
The home page SHALL show summaries for Exotics, Named, Weapons, and Gear, plus an Other summary
when at least one active item is in the Other category. Each summary SHALL show the collected count
over the total count and the rounded percentage collected.

#### Scenario: Catalog loaded
- **WHEN** the home page has loaded the catalog
- **THEN** it shows collected over total and the percentage for each of the four fixed summaries

#### Scenario: Empty summary group
- **WHEN** one of the four fixed summaries has no items
- **THEN** its percentage is zero and its counts are zero

#### Scenario: Other is present
- **WHEN** at least one active item is in the Other category
- **THEN** the page shows an Other summary with its counts and percentage

#### Scenario: Other is empty
- **WHEN** no active item is in the Other category
- **THEN** the page shows no Other summary

### Requirement: Summary type breakdown
The home page SHALL reveal a type breakdown when the pointer hovers over, or keyboard focus enters,
the Exotics, Named, Weapons, or Gear summary card, and SHALL hide it when neither applies. Each entry
SHALL show a type label and its rounded collected percentage within that card. A type with no items
in the card SHALL be omitted. The Other card SHALL have no breakdown.

#### Scenario: Exotics breakdown
- **WHEN** the pointer hovers over the Exotics card
- **THEN** it shows a Gear group with the occurring gear slots followed by a Weapons group with the occurring weapon types, each in canonical order

#### Scenario: Named breakdown
- **WHEN** the pointer hovers over the Named card
- **THEN** it shows a Gear group with the occurring gear slots followed by a Weapons group with the occurring weapon types, each in canonical order

#### Scenario: Weapons breakdown
- **WHEN** the pointer hovers over the Weapons card
- **THEN** it shows only the occurring weapon types in canonical order

#### Scenario: Gear breakdown
- **WHEN** the pointer hovers over the Gear card
- **THEN** it shows only the occurring gear slots in canonical order

#### Scenario: Percentage per type
- **WHEN** a card has 2 collected items out of 4 of a type
- **THEN** that type's entry shows 50%

#### Scenario: Type without items
- **WHEN** a card has no items of a type
- **THEN** that type does not appear in its breakdown

#### Scenario: Keyboard focus
- **WHEN** keyboard focus enters a summary card
- **THEN** its breakdown appears without a pointer

#### Scenario: Pointer leaves
- **WHEN** the pointer and keyboard focus leave a summary card
- **THEN** its breakdown is hidden again

#### Scenario: Other card
- **WHEN** the pointer hovers over the Other card
- **THEN** no type breakdown appears

### Requirement: Last sync
The home page SHALL show the last successful sync timestamp in UTC and the stored item count, or
state that the catalog has not been synced.

#### Scenario: Synced catalog
- **WHEN** a successful sync is stored
- **THEN** the page shows its UTC timestamp and the item count

#### Scenario: Never synced
- **WHEN** no successful sync is stored
- **THEN** the page states that the catalog has not been synced

### Requirement: Empty and loading states
The home page SHALL show a loading state before the catalog is read. When the catalog is empty, it
SHALL show a warning that links to the checklist and points to **Refresh catalog**.

#### Scenario: Catalog not loaded yet
- **WHEN** the page is waiting for the catalog
- **THEN** it shows a loading message

#### Scenario: Empty catalog
- **WHEN** the catalog has no active items
- **THEN** the page shows the empty-catalog warning instead of the summaries

### Requirement: Checklist entry point
The home page SHALL link to the checklist.

#### Scenario: Open the checklist
- **WHEN** the user follows the home page link
- **THEN** the checklist opens

### Requirement: Gear mod summary
The home page SHALL show a **Gear mods** summary card with the number of fully complete mods over the
total number of mods and the average power percentage, rounded to a whole percent and labelled
**average power**. The card SHALL have no type breakdown and SHALL appear after the item summary
cards. The home page SHALL link to the mods page.

#### Scenario: Mods loaded
- **WHEN** 4 of 17 mods are fully complete and the average power is 62%
- **THEN** the card shows 4 / 17 and 62% average power

#### Scenario: Mods count and power differ
- **WHEN** 16 of 17 mods are fully complete and the last mod is at half power
- **THEN** the card shows 16 / 17 and a percentage below 100%

#### Scenario: Every mod complete
- **WHEN** every mod has its wanted count at the maximum roll
- **THEN** the card shows 17 / 17 and 100%

#### Scenario: No mods
- **WHEN** the code catalog has no definitions
- **THEN** the card shows 0 / 0 and 0% average power

#### Scenario: Open the mods page
- **WHEN** the user follows the gear-mod link on the home page
- **THEN** the `/mods` page opens
