# dashboard Specification

## Purpose

Defines the `/` home page: the collection summary per rarity and category, the last sync status,
and the entry point to the checklist.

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
