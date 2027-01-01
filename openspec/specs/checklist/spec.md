# checklist Specification

## Purpose

Defines the `/items` checklist: how it loads the catalog, filters and groups rows, saves collection
state, and reports sync status and errors.

## Requirements

### Requirement: Initial load
The checklist SHALL show a loading state until the catalog is read. It SHALL request a freshness
check before loading items and SHALL show a visible error when that check fails.

#### Scenario: Page opens
- **WHEN** the user opens the checklist
- **THEN** the page runs the freshness check and then shows the stored items

#### Scenario: Freshness check fails
- **WHEN** the freshness check throws
- **THEN** the page shows the error message and still loads the stored items

### Requirement: Empty catalog
When no active items exist, the page SHALL show a warning that the catalog is empty and point to
**Refresh catalog**. This state SHALL be distinct from a filter that matches no items.

#### Scenario: No stored items
- **WHEN** the catalog has no active items
- **THEN** the page shows the empty-catalog warning

#### Scenario: No filter matches
- **WHEN** the catalog has items but the filters exclude all of them
- **THEN** the page shows a "no items match" message instead of the empty-catalog warning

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

### Requirement: Rarity and category filters
The page SHALL filter by the selected rarity and category. The category options SHALL be Gear,
Weapons, and Other. The default SHALL include all rarities and categories.

#### Scenario: Filter by rarity
- **WHEN** the user selects a rarity
- **THEN** the page shows only items of that rarity

#### Scenario: Filter by category
- **WHEN** the user selects Other
- **THEN** the page shows only items in the Other category

#### Scenario: Default filters
- **WHEN** the page opens
- **THEN** all rarities and categories are included

### Requirement: Slot/type filter options
The page SHALL provide a slot/type filter defaulting to all types, listing the gear slots and weapon
types that occur among the active items in scope. Gear slots SHALL precede weapon types, each
category SHALL be its own labelled group when both appear, and each group SHALL follow its canonical
order. Selecting Other SHALL offer no specific types.

#### Scenario: No category selected
- **WHEN** no category is selected
- **THEN** the options show a Gear group with the occurring gear slots and then a Weapons group with the occurring weapon types

#### Scenario: Gear group order
- **WHEN** the filter offers Mask, Chest, and Kneepads
- **THEN** they appear in the order Mask, Chest, Kneepads

#### Scenario: Weapons group order
- **WHEN** the filter offers every weapon type
- **THEN** they appear in the order LMG, Assault Rifle, SMG, Shotgun, Marksman Rifle, Rifle, Pistol

#### Scenario: Gear selected
- **WHEN** the user selects Gear
- **THEN** the options list the gear slots that occur and no weapon types

#### Scenario: Weapons selected
- **WHEN** the user selects Weapons
- **THEN** the options list the weapon types that occur and no gear slots

#### Scenario: Other selected
- **WHEN** the user selects Other
- **THEN** the filter offers no specific types

### Requirement: Slot/type filtering
Selecting a gear slot or weapon type SHALL limit the rows to items with that classification and
SHALL combine with the rarity, category, search, and hide-collected filters. Changing the category
SHALL reset the filter to all types when the selected type no longer occurs in that category.

#### Scenario: Filter by gear slot
- **WHEN** the user selects Chest
- **THEN** the page shows only items whose gear slot is chest

#### Scenario: Filter by weapon type
- **WHEN** the user selects Marksman Rifle
- **THEN** the page shows only items whose weapon type is marksman rifle

#### Scenario: Type combines with another filter
- **WHEN** the user selects a type and a rarity
- **THEN** the page shows only items matching both

#### Scenario: Selected type does not apply to the new category
- **WHEN** the user selects a gear slot and then changes the category to Weapons
- **THEN** the slot/type filter returns to all types

#### Scenario: Category changes to Other
- **WHEN** the user changes the category to Other
- **THEN** the slot/type filter returns to all types

### Requirement: Hide collected
When **Hide collected** is enabled, the page SHALL show only items without a collection timestamp.
The page SHALL remember the user's choice per browser and restore it on the next load, defaulting to
off when nothing is stored. The automatic reveal for a long search SHALL change the checkbox only for
that search and SHALL NOT change the remembered choice.

#### Scenario: Hide collected is on
- **WHEN** the user enables **Hide collected**
- **THEN** the page hides every item whose `CollectedUtc` is set

#### Scenario: Choice survives a reload
- **WHEN** the user enables **Hide collected** and reloads the checklist
- **THEN** the checkbox is still enabled and collected items stay hidden

#### Scenario: Manual change is remembered
- **WHEN** the user unchecks **Hide collected** themselves
- **THEN** a reload starts with the checkbox unchecked

#### Scenario: Search reveal leaves the remembered choice
- **WHEN** a long search automatically unchecks **Hide collected** and the user then clears the
  search
- **THEN** the checkbox returns to the remembered choice and a reload keeps that choice

### Requirement: Search reveals collected items
When the trimmed search term has at least four characters, **Hide collected** is enabled, and the current filters match no items with the filter on but at least one with it off, the checklist SHALL disable **Hide collected** and show those matches. When the search then drops below four characters, it SHALL re-enable **Hide collected** if the checklist disabled it for that search. Only search input SHALL trigger either change, and a manual checkbox change SHALL end the automatic behavior.

#### Scenario: Long search reveals collected matches
- **WHEN** the search holds at least four characters, the current filters with **Hide collected** enabled match no items, and the same filters without it match at least one
- **THEN** the page unchecks **Hide collected** and shows the matching items, including collected ones

#### Scenario: Short search does not reveal collected matches
- **WHEN** the search holds fewer than four characters and matches nothing with **Hide collected** enabled, although it would match with the filter disabled
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Search matches nothing either way
- **WHEN** a search of at least four characters matches no items with **Hide collected** enabled and still matches none with it disabled
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Another filter excludes the search matches
- **WHEN** the rarity, category, or slot/type filter excludes every item matching the search, so disabling **Hide collected** would still match nothing
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Enabling the filter does not trigger the reset
- **WHEN** the user enables **Hide collected** while the search already holds at least four characters and no rows match
- **THEN** the page keeps **Hide collected** enabled and shows the no-match message

#### Scenario: Search shortened or cleared restores the filter
- **WHEN** the page disabled **Hide collected** for a long search and the user then deletes characters so fewer than four remain, including clearing the box
- **THEN** the page checks **Hide collected** again and hides collected items

#### Scenario: Searching again reveals collected matches anew
- **WHEN** the page restored **Hide collected** and the user then types a new search of at least four characters that only matches collected items
- **THEN** the page disables **Hide collected** again

#### Scenario: Manual uncheck is not restored
- **WHEN** the user disables **Hide collected** themselves and then clears the search
- **THEN** the page leaves **Hide collected** disabled

#### Scenario: Manual re-check ends the automatic behavior
- **WHEN** the page disabled **Hide collected** for a long search and the user enables it again while the search still holds at least four characters
- **THEN** clearing the search leaves **Hide collected** enabled

### Requirement: Grouping and progress
The page SHALL group visible items by `"<category> · <raw slot text>"`. Groups SHALL be ordered by
category — Gear, Weapons, then Other — and within a category by canonical slot or type order. A
recognized slot or type SHALL show its canonical label. Groups with an unrecognized type SHALL follow
the recognized types in their category, ordered case-insensitively by raw text. Each group SHALL
show its collected count over its total count, and the page SHALL show the collected count and
rounded percentage across all active items.

#### Scenario: Gear groups are ordered by slot
- **WHEN** the visible gear includes Mask, Backpack, and Kneepads
- **THEN** the groups appear in the order Mask, Backpack, Kneepads

#### Scenario: Weapon groups are ordered by type
- **WHEN** the visible weapons include Rifle, LMG, and Marksman Rifle
- **THEN** the groups appear in the order LMG, Marksman Rifle, Rifle

#### Scenario: Categories are not interleaved
- **WHEN** the visible items include gear and weapons
- **THEN** every Gear group precedes every Weapons group, and Other groups come last

#### Scenario: Unknown type follows the recognized types
- **WHEN** a category has a recognized type and an item with unrecognized slot text
- **THEN** the unrecognized group follows the recognized groups and is named after its raw text

#### Scenario: Grouped rows
- **WHEN** the catalog contains gear and weapons in several slots
- **THEN** the page shows one group per category and slot with its own collected count

#### Scenario: Unknown type grouping
- **WHEN** two items have different unrecognized slot texts
- **THEN** they appear in separate groups named after their raw slot text, ordered case-insensitively

#### Scenario: Overall progress
- **WHEN** the catalog is loaded
- **THEN** the page shows how many of all active items are collected and the rounded percentage

### Requirement: Toggle persistence
Toggling a checkbox SHALL save the new collection state immediately. On success the row SHALL
reflect the stored timestamp. On failure the page SHALL show an error naming the item and SHALL NOT
treat the change as saved.

#### Scenario: Checkbox saved
- **WHEN** the user toggles an item and the save succeeds
- **THEN** the row shows the stored collection state

#### Scenario: Checkbox save fails
- **WHEN** the save throws
- **THEN** the page shows an error that names the item

### Requirement: Sync status
The page SHALL show the last successful sync as a relative age and the stored item count, or state
that the catalog has not been synced. While a refresh runs it SHALL show a spinner and disable
**Refresh catalog**.

#### Scenario: Recently synced
- **WHEN** a successful sync is stored
- **THEN** the page shows its relative age and the item count

#### Scenario: Refresh in progress
- **WHEN** a refresh is running
- **THEN** the page shows a spinner and the refresh button is disabled

### Requirement: Manual refresh feedback
A manual refresh SHALL reload the checklist and show the counts of added, updated, and deactivated
items plus the total. A failed refresh SHALL show the error and keep the stored catalog.

#### Scenario: Manual refresh succeeds
- **WHEN** the user presses **Refresh catalog** and the refresh succeeds
- **THEN** the page reloads the rows and shows the refresh counts

#### Scenario: Manual refresh fails
- **WHEN** the refresh throws
- **THEN** the page shows the error and the previously stored items remain

### Requirement: Item links
Each row SHALL link to the item's ProtoTrack page in a new tab.

#### Scenario: Open an item on ProtoTrack
- **WHEN** the user activates an item's link
- **THEN** the item's ProtoTrack page opens in a new tab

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

### Requirement: Rarity colour coding

Each checklist row SHALL show its rarity as a visible colour accent using Exotic `#FF6337` and Named `#FFAF10`, and SHALL also show the rarity as text. The colour SHALL NOT be the only way to tell the two rarities apart. A collected row SHALL keep both its collected state and its rarity cue.

#### Scenario: Exotic row
- **WHEN** the checklist shows an exotic item
- **THEN** its row carries the Exotic colour accent and the text "Exotic"

#### Scenario: Named row
- **WHEN** the checklist shows a named item
- **THEN** its row carries the Named colour accent and the text "Named"

#### Scenario: Collected row
- **WHEN** an item is collected
- **THEN** its row still shows the rarity accent and text alongside the collected marker

### Requirement: Item stats on hover

The checklist SHALL reveal the stored attribute summary when the pointer hovers over, or keyboard
focus enters, an item row, and SHALL hide the panel when neither applies. Each stored attribute SHALL
be its own entry. Where the layout has room, the panel SHALL also show the item's talent name and
description. The panel SHALL NOT change the row's height.

#### Scenario: Attributes shown
- **WHEN** the pointer hovers over a row whose item has stored attributes
- **THEN** the row reveals each stored attribute as a separate entry

#### Scenario: Talent included
- **WHEN** the layout is wide enough for the talent section
- **THEN** the row's panel also shows the item's talent name and description

#### Scenario: Keyboard focus
- **WHEN** keyboard focus enters an item row
- **THEN** its panel appears without a pointer

#### Scenario: Pointer and focus leave
- **WHEN** the pointer and keyboard focus leave the row
- **THEN** the panel is hidden again

#### Scenario: No layout shift
- **WHEN** a panel opens
- **THEN** the rows below it do not move

### Requirement: Talent on narrow layouts

When the stats panel does not have room for the talent, the checklist SHALL move the talent name and
description to a separate popover on the talent field, opened by hover or keyboard focus. An item with
no talent SHALL show no talent detail. A wide layout SHALL NOT show the talent twice.

#### Scenario: Narrow layout talent popover
- **WHEN** the layout is too narrow for the talent section and the pointer hovers over the talent name
- **THEN** a separate panel shows that talent's name and description

#### Scenario: Talent focus
- **WHEN** keyboard focus enters the talent field on a narrow layout
- **THEN** its panel appears without a pointer

#### Scenario: No talent
- **WHEN** the item has no stored talent
- **THEN** the talent field shows no panel

#### Scenario: Wide layout
- **WHEN** the layout has room for the talent section
- **THEN** the talent field does not open a second panel

### Requirement: Panel placement

A panel SHALL open below its anchor when there is room and above it when there is more room above
than below. Opening a panel SHALL NOT extend the page or move the viewport.

#### Scenario: Room below
- **WHEN** the pointer hovers a row near the top of the window
- **THEN** its panel opens below the row

#### Scenario: No room below
- **WHEN** the pointer hovers a row near the bottom of the window and the panel would not fit below it
- **THEN** the panel opens above the row

#### Scenario: Last row of the page
- **WHEN** the pointer hovers the last row at the bottom of the page
- **THEN** the panel opens above the row and the page does not grow or scroll

### Requirement: Missing attribute fallback

When an item has no stored attributes, its stats panel SHALL state that the stats are not listed and
SHALL offer a link to a Fandom wiki search for the item name. The link SHALL open in a new tab and
SHALL NOT cause the app to fetch the wiki.

#### Scenario: No stored attributes
- **WHEN** the pointer hovers over a row whose item has no stored attributes
- **THEN** the panel says the stats are not listed and shows the wiki link

#### Scenario: Wiki link opens
- **WHEN** the user activates the wiki link
- **THEN** a Fandom wiki search for the item name opens in a new tab

### Requirement: Checklist authoring and confirmation controls

The checklist SHALL show pending removals with a **Deactivate** and a **Keep** action for each, an
**Add item** button in the top toolbar, and an edit button next to each row's external link. Both
add and edit SHALL open the item modal defined in **Add and edit item modal**. The checklist SHALL
also apply the hidden acquisition sources preference, hiding an item only when every one of its
acquisition source titles is hidden.

#### Scenario: Pending removal listed
- **WHEN** a pending removal exists
- **THEN** the checklist shows its name with **Deactivate** and **Keep** actions

#### Scenario: Add and edit reachable
- **WHEN** the checklist is shown
- **THEN** **Add item** is next to **Refresh catalog** and every row has an edit button beside its external link

#### Scenario: Hidden source hides only its items
- **WHEN** a source title is hidden
- **THEN** items whose acquisition consists only of hidden titles are not shown, and all others remain visible
