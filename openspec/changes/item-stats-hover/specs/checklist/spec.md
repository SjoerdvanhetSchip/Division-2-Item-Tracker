# Spec Delta

## ADDED Requirements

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
