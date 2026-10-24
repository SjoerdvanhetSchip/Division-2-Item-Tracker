# Spec Delta

## ADDED Requirements

### Requirement: Slot/type classification storage
An insert or update SHALL store the entry's category, gear slot, weapon type, and raw slot text. A
change to any of them SHALL count as a catalog update. A refresh SHALL reapply the classification
from the source's slot text, so a vocabulary change takes effect without losing collection state.

#### Scenario: New gear item stores its slot
- **WHEN** an entry with category Gear and slot text `Chest` is inserted
- **THEN** the stored item has the chest gear slot and no weapon type

#### Scenario: New weapon item stores its type
- **WHEN** an entry with category Weapon and slot text `LMG` is inserted
- **THEN** the stored item has the LMG weapon type and no gear slot

#### Scenario: Unknown type is stored without a classification
- **WHEN** an entry's slot text is not in its category vocabulary
- **THEN** the stored item keeps the raw text and both type fields are empty

#### Scenario: Unknown category is stored as Other
- **WHEN** an entry's category is Other
- **THEN** the stored item is in Other and both type fields are empty

#### Scenario: Type changes
- **WHEN** a stored item's slot text changes from `Rifle` to `Marksman Rifle`
- **THEN** the refresh updates the raw text and weapon type and counts the item as updated

#### Scenario: Reclassification on refresh
- **WHEN** a stored item has an empty type and its slot text is now recognized
- **THEN** the next refresh stores the matching type

#### Scenario: Collection survives a type change
- **WHEN** a collected item's type classification changes during a refresh
- **THEN** its collection timestamp is unchanged
