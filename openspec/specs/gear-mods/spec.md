# gear-mods Specification

## Purpose

Tracks a fixed catalog of gear mods: the wanted count per mod and the roll of every collected copy, so
a player can see which mods are done and how strong the collected copies are.

## Requirements

### Requirement: Fixed gear-mod catalog

The system SHALL provide a fixed catalog of 17 gear mods in code, grouped as Offensive (3),
Defensive (11), and Utility (3). Each definition SHALL have a stable key, a display name, a group, a
unit, a minimum, and a maximum, with the minimum below the maximum. Percent bounds SHALL lie on a
0.1 grid and armor bounds SHALL be whole armor points, so every bound is on its unit's slider step.
The catalog SHALL NOT be fetched, parsed, or stored as catalog rows.

#### Scenario: Fresh database

- **WHEN** the application starts with a database that has no gear-mod state
- **THEN** the mods page shows every definition in the code catalog

#### Scenario: Catalog contents

- **WHEN** the application loads the code catalog
- **THEN** it contains the 3 Offensive mods (Critical Hit Chance, Critical Hit Damage, Headshot
  Damage), the 11 Defensive mods (Armor On Kill, Bleed Resistance, Blind/Deaf Resistance, Burn
  Resistance, Disorient Resistance, Disrupt Resistance, Ensnare Resistance, Incoming Repairs,
  Protection from Elites, Pulse Resistance, Shock Resistance), and the 3 Utility mods (Repair
  Skills, Skill Duration, Skill Haste)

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
`TimeProvider`. A roll outside the range SHALL be clamped to the nearest bound, and a roll SHALL be
rounded to its unit's precision before it is stored: one decimal for percent mods and whole armor
points for armor mods. Editing or removing a copy SHALL persist immediately, and removing a copy
that no longer exists SHALL do nothing. A fourth copy SHALL be rejected. An unknown mod key or copy
id SHALL throw an `InvalidOperationException` that includes the key or id.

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

- **WHEN** a percent-mod copy roll has more than one decimal
- **THEN** the stored roll is rounded to one decimal

#### Scenario: Armor roll precision

- **WHEN** a copy of Armor On Kill has a roll of 17452.4
- **THEN** the stored roll is 17452 armor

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

- **WHEN** a mod spans 1.0% to 10.0% and its copy is at 1.0%
- **THEN** the mod shows 10%, not 0%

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

- **WHEN** 4 of 17 mods are fully complete and the average completion is 62%
- **THEN** the page shows 4 of 17 and 62%

#### Scenario: Overall 100%

- **WHEN** every mod has its wanted count at the maximum roll
- **THEN** the home summary shows every mod complete and 100%

#### Scenario: Lower target keeps copies

- **WHEN** a mod has 3 copies and the wanted count drops to 1
- **THEN** all copies remain stored, the best copy counts, and the mod is complete only if that copy is at the maximum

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

### Requirement: Mods collapse and expand

Each group heading and each mod header SHALL carry a toggle button that collapses and expands it and
reports whether it is expanded. Collapsing a group SHALL hide its mod rows and keep its heading.
Collapsing a mod SHALL hide its copy editors, its empty message, and its **Add collected copy**
action, and SHALL keep its header line.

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

#### Scenario: Keyboard toggle

- **WHEN** the user focuses a toggle with the keyboard and activates it
- **THEN** the section collapses or expands and the toggle reports its new state

### Requirement: Remembered collapse state

Every group and mod SHALL start expanded when no state is stored. The collapsed state of each group
and each mod SHALL be remembered per browser and restored on the next visit, so a reload keeps what
the user collapsed. A remembered key that no longer exists in the catalog SHALL have no visible
effect.

#### Scenario: Initial state

- **WHEN** the user opens `/mods` with no remembered state
- **THEN** every group and every mod is expanded

#### Scenario: Reload restores

- **WHEN** the user collapses a mod and reloads the page
- **THEN** the mod is still collapsed

#### Scenario: Collapsed group is remembered

- **WHEN** the user collapses a group and reloads the page
- **THEN** the group is still collapsed and its mods are hidden

#### Scenario: Retired mod key

- **WHEN** a remembered collapsed key no longer exists in the catalog
- **THEN** it has no visible effect and the remaining remembered state still applies

### Requirement: Copy sort order

The mods page SHALL offer a **Sort copies by roll** button that orders every mod's copy editors by
roll, highest on the left. Sorting SHALL affect display only: stored order, rolls, collected times,
completion, and wanted count SHALL NOT change. Equal rolls SHALL stay in stored order. A save SHALL
keep the order applied, and a reload SHALL start unsorted.

#### Scenario: Sort copies

- **WHEN** a mod has copies at 1.5%, 6.0%, and 3.0% and the user presses **Sort copies by roll**
- **THEN** the copy editors show 6.0%, 3.0%, and 1.5% from left to right

#### Scenario: Equal rolls

- **WHEN** two copies share a roll and the user presses **Sort copies by roll**
- **THEN** those copies keep their stored order relative to each other

#### Scenario: Edit while sorted

- **WHEN** the copies are sorted and the user lowers the leftmost copy below its neighbor
- **THEN** the copy editors reorder so the highest roll is still on the left

#### Scenario: Stored data unaffected

- **WHEN** the user sorts the copies and reloads the page
- **THEN** every roll and collected time is unchanged, the copies return to the collected order, and the page starts unsorted
