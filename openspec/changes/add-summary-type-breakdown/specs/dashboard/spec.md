# Spec Delta

## ADDED Requirements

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
