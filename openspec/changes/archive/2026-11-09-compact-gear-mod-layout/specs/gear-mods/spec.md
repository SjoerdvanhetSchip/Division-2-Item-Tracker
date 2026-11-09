# Spec Delta

## MODIFIED Requirements

### Requirement: Mods page

The `/mods` page SHALL show a loading state until the mods are read, then one section per group in
canonical order. Each mod SHALL show its name and its wanted-count control on one header line, with
its collected and wanted counts, its power percentage, and a **Complete** marker only at 100%. Each
mod SHALL show one editable slider and one editable value box per collected copy. Each slider SHALL
offer the mod's minimum and maximum with the unit's step and SHALL show the roll at the unit's
precision; each value box SHALL show the stored roll with the mod's unit and SHALL accept a typed roll,
which the page rounds to that precision before saving: one decimal for percent mods and whole armor
points for armor mods. The page SHALL offer an **Add collected copy** action while the mod has fewer
than three copies and a remove action for each copy. Each change SHALL save immediately. A failed save
SHALL show an error naming the mod and SHALL show the stored state rather than the rejected edit. The
page SHALL show an empty message when the code catalog has no definitions.

#### Scenario: Page loads

- **WHEN** the user opens `/mods`
- **THEN** the page shows a loading state and then every mod in its group

#### Scenario: Group order

- **WHEN** the mods page shows all three groups
- **THEN** Offensive appears before Defensive, and Defensive before Utility

#### Scenario: Slider bounds

- **WHEN** a mod spans 0.5% to 6.0%
- **THEN** its copy slider moves from 0.5 to 6.0 in 0.1 steps and shows the value with one decimal

#### Scenario: Armor slider bounds

- **WHEN** Armor On Kill spans 1,500 to 19,000 armor
- **THEN** its copy slider moves from 1,500 to 19,000 in whole armor points and shows no decimal

#### Scenario: Power and complete marker

- **WHEN** a mod has a wanted count of 2, one copy at the maximum roll, and no second copy
- **THEN** the row shows 1/2 and 50% and no **Complete** marker

#### Scenario: Complete marker

- **WHEN** every counted copy is at the maximum roll
- **THEN** the row shows **Complete** and 100%

#### Scenario: Add and remove actions

- **WHEN** a mod has fewer than three copies
- **THEN** the page offers **Add collected copy**, and every copy has a remove action

#### Scenario: Add is unavailable at three copies

- **WHEN** a mod already has three copies
- **THEN** the page does not offer **Add collected copy**

#### Scenario: Save fails

- **WHEN** a target or copy save throws
- **THEN** the page shows an error that names the mod and reloads the stored state

## ADDED Requirements

### Requirement: Compact mod header

Each mod SHALL render as a compact card whose header line holds the mod name, the collected count over
the wanted count, the power percentage, and the **Complete** marker, with the wanted-count control at
the right end of that line. The copy editors, the empty message, and the **Add collected copy** action
SHALL sit below that header line. The page SHALL NOT render a separate controls line under the name.

#### Scenario: Header line

- **WHEN** the mods page shows a mod
- **THEN** its name, counts, percentage, and optional **Complete** marker are on one line and the wanted-count control is at the right of that line

#### Scenario: Narrow header

- **WHEN** the viewport is too narrow for the name and the wanted-count control on one line
- **THEN** the header wraps and the wanted-count control stays visible

### Requirement: Side-by-side copy editors

The copy editors of one mod SHALL be arranged side by side in up to three equal-width columns, one
column per collected copy. A mod with fewer than three copies SHALL use only as many columns as it has
copies. Each column SHALL hold that copy's slider, its value box, and its remove action. Below 700px
viewport width the columns SHALL stack into one column.

#### Scenario: Three copies

- **WHEN** a mod has three collected copies
- **THEN** the three editors share one row as three columns

#### Scenario: One copy

- **WHEN** a mod has one collected copy
- **THEN** its editor occupies a single column and no empty editor is rendered

#### Scenario: Narrow viewport

- **WHEN** the viewport is 700px wide or narrower
- **THEN** the copy editors stack into one column

### Requirement: Typed copy value

Each copy SHALL have a number box beside its slider that shows the stored roll and accepts a typed one.
The box SHALL label the roll with the mod's unit and SHALL round a typed roll to that unit's precision.
Committing the box with blur or Enter SHALL save the value through the same clamping and rounding as
the slider. Text that cannot be read as a number SHALL restore the stored roll without saving. After a
save the slider and the box SHALL show the same roll.

#### Scenario: Type a roll

- **WHEN** the user types 5.7 into a percent mod's value box and commits it
- **THEN** the stored roll is 5.7 and the slider moves to 5.7

#### Scenario: Typed roll above the maximum

- **WHEN** the user types 25 into a mod whose maximum is 6.0 and commits it
- **THEN** the stored roll is 6.0

#### Scenario: Unreadable entry

- **WHEN** the user empties a value box and commits it
- **THEN** the box shows the stored roll again and nothing is saved

#### Scenario: Unit precision

- **WHEN** an armor copy is stored at 17452
- **THEN** its value box shows 17452 and the unit "armor"

### Requirement: Collapsible groups and mods

Each group heading and each mod header SHALL carry a toggle button that collapses and expands it and
reports whether it is expanded. Every group and mod SHALL start expanded, and the state SHALL NOT
survive a reload. Collapsing a group SHALL hide its mod rows and keep its heading. Collapsing a mod
SHALL hide its copy editors, its empty message, and its **Add collected copy** action, and SHALL keep
its header line.

#### Scenario: Collapse a group

- **WHEN** the user collapses the Offensive group
- **THEN** its heading stays and its mods are hidden

#### Scenario: Expand a group

- **WHEN** the user expands a collapsed group
- **THEN** its mods are shown again

#### Scenario: Collapse a mod

- **WHEN** the user collapses a mod
- **THEN** its header line, counts, percentage, and wanted-count control stay visible and its copy editors are hidden

#### Scenario: Collapse keeps mod state

- **WHEN** the user collapses one mod, collapses its group, and expands the group again
- **THEN** that mod is still collapsed and its siblings are expanded

#### Scenario: Initial state

- **WHEN** the user opens `/mods`
- **THEN** every group and every mod is expanded

#### Scenario: Reload resets

- **WHEN** the user collapses a mod and reloads the page
- **THEN** the mod is expanded again

#### Scenario: Keyboard toggle

- **WHEN** the user focuses a toggle with the keyboard and activates it
- **THEN** the section collapses or expands and the toggle reports its new state
