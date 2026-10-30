# Spec Delta

## ADDED Requirements

### Requirement: Fixed gear-mod catalog

The system SHALL provide the gear-mod catalog from a fixed list in code, grouped as Offensive,
Defensive, and Utility. Each definition SHALL have a stable key, a display name, a group, a unit, a
minimum, and a maximum, with the minimum below the maximum and both values on the slider's 0.1 grid.
The catalog SHALL NOT be fetched, parsed, or stored as catalog rows.

#### Scenario: Fresh database

- **WHEN** the application starts with a database that has no gear-mod state
- **THEN** the mods page shows every definition in the code catalog

#### Scenario: No source access

- **WHEN** the application loads the gear-mod catalog
- **THEN** it does not request ProtoTrack, the Fandom wiki, or any other network source

#### Scenario: Definition removed from code

- **WHEN** a stored target or copy references a key that is no longer in the code catalog
- **THEN** the read ignores that key and the stored row is not deleted

### Requirement: Wanted count

Each mod SHALL have a wanted count of 1, 2, or 3, defaulting to 1 when no choice is stored. Setting
the count SHALL persist it immediately. A value outside 1-3 SHALL be rejected. Lowering the wanted
count SHALL NOT delete collected copies.

#### Scenario: Default wanted count

- **WHEN** a mod has no stored target
- **THEN** its wanted count is 1

#### Scenario: Set the wanted count

- **WHEN** the user sets a mod's wanted count to 3
- **THEN** the stored count is 3 and the page shows progress out of 3

#### Scenario: Reject an invalid wanted count

- **WHEN** the user or a caller sets a wanted count of 0 or 4
- **THEN** the change is rejected and the stored count is unchanged

#### Scenario: Lower the wanted count below the copies

- **WHEN** a mod has 3 copies and the user lowers its wanted count to 1
- **THEN** all 3 copies remain stored and the best copy counts toward the wanted count of 1

### Requirement: Collected copies and rolls

A mod SHALL hold at most three collected copies. Each copy SHALL store a roll between the mod's
minimum and maximum and the UTC time it was added. Adding a copy SHALL store the current UTC time from
`TimeProvider`. A roll outside the range SHALL be clamped to the nearest bound, and a roll with more
than one decimal SHALL be rounded to one decimal before it is stored. Editing or removing a copy
SHALL persist immediately, and removing a copy that no longer exists SHALL do nothing. A fourth copy
SHALL be rejected. An unknown mod key or copy id SHALL throw an `InvalidOperationException` that
includes the key or id.

#### Scenario: Add a copy

- **WHEN** the user adds a collected copy to a mod
- **THEN** the stored copy has the current UTC time and a roll inside the mod's range

#### Scenario: Roll below the minimum

- **WHEN** a copy roll is below the mod's minimum
- **THEN** the stored roll is the minimum

#### Scenario: Roll above the maximum

- **WHEN** a copy roll is above the mod's maximum
- **THEN** the stored roll is the maximum

#### Scenario: Roll with too many decimals

- **WHEN** a copy roll has more than one decimal
- **THEN** the stored roll is rounded to one decimal

#### Scenario: Edit a copy

- **WHEN** the user moves a copy's slider
- **THEN** the stored roll is the new value within the mod's range

#### Scenario: Remove a copy

- **WHEN** the user removes a collected copy
- **THEN** that copy is deleted and the mod keeps its other copies

#### Scenario: Remove a missing copy

- **WHEN** the user removes a copy that is already gone
- **THEN** the operation succeeds without changing another copy

#### Scenario: Fourth copy

- **WHEN** a mod already has three collected copies and another is added
- **THEN** the addition fails and three copies remain

#### Scenario: Unknown mod

- **WHEN** a target or copy is written for a key that is not in the code catalog
- **THEN** the write fails with an error that includes the key

### Requirement: Completion and progress

A copy's power SHALL be its roll divided by the mod's maximum, clamped to 0-100%. A mod's completion
SHALL use the highest-power copies up to its wanted count, treating each missing copy as zero, and
SHALL be the average power of those copies. Its displayed percentage SHALL be that completion rounded
to the nearest whole percent. A mod SHALL be complete only when it has at least its wanted count and
every counted copy is at the maximum roll; only then SHALL it show 100%. Copies beyond the wanted
count SHALL NOT contribute, and lowering the wanted count SHALL keep every copy.

The mods page SHALL show each mod's collected count over its wanted count and its power percentage.
The home summary SHALL show the number of fully complete mods over the total number of mods and the
average of the mods' completion rounded to the nearest whole percent; that percentage SHALL reach
100% only when every mod is complete.

#### Scenario: Roll at maximum

- **WHEN** a mod has a wanted count of 1 and its copy is at the maximum roll
- **THEN** the mod shows 100% and is complete

#### Scenario: Roll below maximum

- **WHEN** a mod has a wanted count of 1 and its copy is at half of the maximum roll
- **THEN** the mod shows 50% and is not complete

#### Scenario: Minimum roll

- **WHEN** a mod spans 1.5% to 6.0% and its copy is at 1.5%
- **THEN** the mod shows 25%, not 0%

#### Scenario: Partial count

- **WHEN** a mod has a wanted count of 3 and one copy at the maximum roll
- **THEN** the mod shows 33% and is not complete

#### Scenario: Best copies

- **WHEN** a mod has a wanted count of 2 and copies at the maximum, half, and quarter power
- **THEN** the mod shows 75% and the quarter-power extra does not change it

#### Scenario: Count alone is not complete

- **WHEN** a mod has a wanted count of 2 and 2 copies at half power
- **THEN** the mod shows 50% and is not complete

#### Scenario: Extra copies

- **WHEN** a mod has a wanted count of 1 and 3 copies at the maximum roll
- **THEN** the mod shows 100%, not 300%

#### Scenario: Overall progress

- **WHEN** 4 of 12 mods are fully complete and the average completion is 62%
- **THEN** the page shows 4 of 12 and 62%

#### Scenario: Overall 100%

- **WHEN** every mod has its wanted count at the maximum roll
- **THEN** the home summary shows every mod complete and 100%

#### Scenario: Lower target keeps copies

- **WHEN** a mod has 3 copies and the wanted count drops to 1
- **THEN** all copies remain stored, the best copy counts, and the mod is complete only if that copy is at the maximum

### Requirement: Mods page

The `/mods` page SHALL show a loading state until the mods are read, then one section per group in
canonical order. Each mod SHALL show its name, its wanted-count control, its collected and wanted
counts, its power percentage, and a **Complete** marker only at 100%. Each mod SHALL also show one
editable slider per collected copy with its value. Each slider SHALL offer the mod's
minimum and maximum with a 0.1 step and SHALL label its value with the mod's unit and one decimal.
The page SHALL offer an **Add collected copy** action while the mod has fewer than three copies and a
remove action for each copy. Each change SHALL save immediately. A failed save SHALL show an error
naming the mod and SHALL show the stored state rather than the rejected edit. The page SHALL show an
empty message when the code catalog has no definitions.

#### Scenario: Page loads

- **WHEN** the user opens `/mods`
- **THEN** the page shows a loading state and then every mod in its group

#### Scenario: Group order

- **WHEN** the mods page shows all three groups
- **THEN** Offensive appears before Defensive, and Defensive before Utility

#### Scenario: Slider bounds

- **WHEN** a mod spans 1.5% to 6.0%
- **THEN** its copy slider moves from 1.5 to 6.0 in 0.1 steps and shows the value with one decimal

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
