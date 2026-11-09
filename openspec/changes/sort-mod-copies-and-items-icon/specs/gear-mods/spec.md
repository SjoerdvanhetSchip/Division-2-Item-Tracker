# Spec Delta

## ADDED Requirements

### Requirement: Copy sort order

The mods page SHALL offer a toggle that orders every mod's copy editors by roll, highest on the left,
and reports whether it is active. Sorting SHALL affect display only: stored order, rolls, collected
times, completion, and wanted count SHALL NOT change. Equal rolls SHALL stay in stored order. Turning
the toggle off SHALL restore the stored order, a save SHALL re-apply the order, and a reload SHALL start
unsorted.

#### Scenario: Sort copies

- **WHEN** a mod has copies at 1.5%, 6.0%, and 3.0% and the user turns sorting on
- **THEN** the copy editors show 6.0%, 3.0%, and 1.5% from left to right

#### Scenario: Turn sorting off

- **WHEN** the user turns the sort toggle off
- **THEN** the copies return to the order they were collected

#### Scenario: Equal rolls

- **WHEN** two copies share a roll and sorting is on
- **THEN** those copies keep their stored order relative to each other

#### Scenario: Edit while sorted

- **WHEN** sorting is on and the user lowers the leftmost copy below its neighbor
- **THEN** the copy editors reorder so the highest roll is still on the left

#### Scenario: Stored data unaffected

- **WHEN** the user sorts the copies and reloads the page
- **THEN** every roll and collected time is unchanged and the page starts unsorted
