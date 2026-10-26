# Spec Delta

## ADDED Requirements

### Requirement: Responsive item columns

Each checklist row SHALL present its rarity, name, slot/type, brand or variant, talent, and drop
location in aligned columns with the collection checkbox and the ProtoTrack link. A header SHALL
label the columns on the wide layout; on narrower layouts the fields SHALL wrap or stack with a label
per field and SHALL NOT cause horizontal scrolling. Long text SHALL be truncated with an ellipsis and
SHALL remain available in full.

#### Scenario: Wide viewport
- **WHEN** the checklist is shown in a wide window
- **THEN** the row fields appear side by side in aligned columns under their labels

#### Scenario: Narrow viewport
- **WHEN** the window is narrower than the full column layout
- **THEN** the fields wrap or stack below one another and the page does not scroll horizontally

#### Scenario: Long drop location
- **WHEN** an item's drop location is longer than its column
- **THEN** the row truncates the text with an ellipsis and the full text remains available

#### Scenario: Controls remain usable
- **WHEN** the row is in any supported layout
- **THEN** the collection checkbox, item name, and ProtoTrack link are visible and operable

#### Scenario: Group headings survive the reflow
- **WHEN** the columns change with the viewport
- **THEN** each group heading and its collected count remain visible above its rows
