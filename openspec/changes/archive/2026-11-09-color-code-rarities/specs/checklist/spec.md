# Spec Delta

## ADDED Requirements

### Requirement: Rarity colour coding

Each checklist row SHALL show its rarity as a visible colour accent using Exotic `#FF6337` and Named
`#FFAF10`, and SHALL also show the rarity as text. The colour SHALL NOT be the only way to tell the
two rarities apart. A collected row SHALL keep both its collected state and its rarity cue.

#### Scenario: Exotic row
- **WHEN** the checklist shows an exotic item
- **THEN** its row carries the Exotic colour accent and the text "Exotic"

#### Scenario: Named row
- **WHEN** the checklist shows a named item
- **THEN** its row carries the Named colour accent and the text "Named"

#### Scenario: Collected row
- **WHEN** an item is collected
- **THEN** its row still shows the rarity accent and text alongside the collected marker
