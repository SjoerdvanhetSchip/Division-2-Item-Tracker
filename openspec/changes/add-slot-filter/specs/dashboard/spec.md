# Spec Delta

## MODIFIED Requirements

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
