# Spec Delta

## MODIFIED Requirements

### Requirement: Search
The page SHALL filter items as the user types, case-insensitively, by name, talent name, brand or
variant, the raw slot text, including the text of an item with an unrecognized type, and the
acquisition (drop location) text.

#### Scenario: Search matches a talent
- **WHEN** the user types part of a talent name
- **THEN** the page shows the items whose talent name contains the text

#### Scenario: Search matches a slot
- **WHEN** the user types part of a slot or type name
- **THEN** the page shows the items whose raw slot text contains the text

#### Scenario: Search matches a drop location
- **WHEN** the user types part of an acquisition or drop location
- **THEN** the page shows the items whose acquisition text contains the text

#### Scenario: Drop-location search ignores case
- **WHEN** the user types a drop location in a different case
- **THEN** the page still shows the matching items
