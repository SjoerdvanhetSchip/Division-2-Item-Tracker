# checklist Specification

## Purpose

Defines the `/items` checklist: how it loads the catalog, filters and groups rows, saves collection
state, and reports sync status and errors.

## Requirements

### Requirement: Initial load
The checklist SHALL show a loading state until the catalog is read. It SHALL request a freshness
check before loading items and SHALL show a visible error when that check fails.

#### Scenario: Page opens
- **WHEN** the user opens the checklist
- **THEN** the page runs the freshness check and then shows the stored items

#### Scenario: Freshness check fails
- **WHEN** the freshness check throws
- **THEN** the page shows the error message and still loads the stored items

### Requirement: Empty catalog
When no active items exist, the page SHALL show a warning that the catalog is empty and point to
**Refresh catalog**. This state SHALL be distinct from a filter that matches no items.

#### Scenario: No stored items
- **WHEN** the catalog has no active items
- **THEN** the page shows the empty-catalog warning

#### Scenario: No filter matches
- **WHEN** the catalog has items but the filters exclude all of them
- **THEN** the page shows a "no items match" message instead of the empty-catalog warning

### Requirement: Search
The page SHALL filter items as the user types, case-insensitively, by name, talent name, brand or
variant, and slot.

#### Scenario: Search matches a talent
- **WHEN** the user types part of a talent name
- **THEN** the page shows the items whose talent name contains the text

### Requirement: Rarity and category filters
The page SHALL filter by the selected rarity and category. The default SHALL include all rarities
and both categories.

#### Scenario: Filter by rarity
- **WHEN** the user selects a rarity
- **THEN** the page shows only items of that rarity

#### Scenario: Default filters
- **WHEN** the page opens
- **THEN** all rarities and both categories are included

### Requirement: Hide collected
When **Hide collected** is enabled, the page SHALL show only items without a collection timestamp.

#### Scenario: Hide collected is on
- **WHEN** the user enables **Hide collected**
- **THEN** the page hides every item whose `CollectedUtc` is set

### Requirement: Grouping and progress
The page SHALL group visible items by `"<category> · <slot>"` and order the groups
case-insensitively. Each group SHALL show its collected count over its total count. The page SHALL
show the collected count and rounded percentage across all active items.

#### Scenario: Grouped rows
- **WHEN** the catalog contains gear and weapons in several slots
- **THEN** the page shows one group per category and slot with its own collected count

#### Scenario: Overall progress
- **WHEN** the catalog is loaded
- **THEN** the page shows how many of all active items are collected and the rounded percentage

### Requirement: Toggle persistence
Toggling a checkbox SHALL save the new collection state immediately. On success the row SHALL
reflect the stored timestamp. On failure the page SHALL show an error naming the item and SHALL NOT
treat the change as saved.

#### Scenario: Checkbox saved
- **WHEN** the user toggles an item and the save succeeds
- **THEN** the row shows the stored collection state

#### Scenario: Checkbox save fails
- **WHEN** the save throws
- **THEN** the page shows an error that names the item

### Requirement: Sync status
The page SHALL show the last successful sync as a relative age and the stored item count, or state
that the catalog has not been synced. While a refresh runs it SHALL show a spinner and disable
**Refresh catalog**.

#### Scenario: Recently synced
- **WHEN** a successful sync is stored
- **THEN** the page shows its relative age and the item count

#### Scenario: Refresh in progress
- **WHEN** a refresh is running
- **THEN** the page shows a spinner and the refresh button is disabled

### Requirement: Manual refresh feedback
A manual refresh SHALL reload the checklist and show the counts of added, updated, and deactivated
items plus the total. A failed refresh SHALL show the error and keep the stored catalog.

#### Scenario: Manual refresh succeeds
- **WHEN** the user presses **Refresh catalog** and the refresh succeeds
- **THEN** the page reloads the rows and shows the refresh counts

#### Scenario: Manual refresh fails
- **WHEN** the refresh throws
- **THEN** the page shows the error and the previously stored items remain

### Requirement: Item links
Each row SHALL link to the item's ProtoTrack page in a new tab.

#### Scenario: Open an item on ProtoTrack
- **WHEN** the user activates an item's link
- **THEN** the item's ProtoTrack page opens in a new tab
