# Spec Delta

## ADDED Requirements

### Requirement: Gear mod summary

The home page SHALL show a **Gear mods** summary card with the number of fully complete mods over the
total number of mods and the average power percentage, rounded to a whole percent and labelled
**average power**. The card SHALL have no type breakdown and SHALL appear after the item summary
cards. The home page SHALL link to the mods page.

#### Scenario: Mods loaded

- **WHEN** 4 of 12 mods are fully complete and the average power is 62%
- **THEN** the card shows 4 / 12 and 62% average power

#### Scenario: Mods count and power differ

- **WHEN** 11 of 12 mods are fully complete and the last mod is at half power
- **THEN** the card shows 11 / 12 and a percentage below 100%

#### Scenario: Every mod complete

- **WHEN** every mod has its wanted count at the maximum roll
- **THEN** the card shows 12 / 12 and 100%

#### Scenario: No mods

- **WHEN** the code catalog has no definitions
- **THEN** the card shows 0 / 0 and 0% average power

#### Scenario: Open the mods page

- **WHEN** the user follows the gear-mod link on the home page
- **THEN** the `/mods` page opens
