# Spec Delta

## MODIFIED Requirements

### Requirement: Lookup population during sync

A refresh SHALL collect distinct non-empty brand or variant values and distinct acquisition source
titles from the fetched entries into the lookup tables, keeping existing lookup rows for values that
remain and adding rows for new values. Brand rows SHALL be keyed by the entry's category as well as
its text. For every non-user-owned stored item, the refresh SHALL map its brand and acquisition links
from the entry, clearing links for sources no longer listed. Collection state, first-seen timestamps,
and user-owned items SHALL be untouched.

#### Scenario: New brand and source appear

- **WHEN** a refresh introduces a brand and an acquisition title not seen before
- **THEN** new lookup rows are created and linked to the matching items

#### Scenario: Source title disappears from an item

- **WHEN** a non-user-owned item's acquisition list drops a source
- **THEN** that item's link to the source is removed while the lookup row stays for other items

#### Scenario: User-owned item is untouched

- **WHEN** a refresh sees a user-owned item
- **THEN** its brand, acquisition links, and perfect-variant flag are unchanged
