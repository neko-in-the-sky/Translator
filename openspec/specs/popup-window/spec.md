# Pop-up Window Specification

## Purpose

The answer appears in a small window next to the cursor and gets out of the way as soon as the user goes back to work. This covers when the pop-up may appear, where it appears and how large it is, and how it goes away.

## Requirements

### Requirement: Full-screen suppression

While another application fills the screen, a lookup SHALL do nothing, unless that application is on the `AllowedFullscreenApps` list.

#### Scenario: Presentation is running

- **GIVEN** a PowerPoint slide show fills the screen and the default list is in use
- **WHEN** the user presses Ctrl+Space
- **THEN** no pop-up appears

#### Scenario: Allowed browser

- **GIVEN** Firefox fills the screen and the default list is in use
- **WHEN** the user copies a word and presses Ctrl+Space
- **THEN** the pop-up appears over Firefox

### Requirement: Allow-list matching

An entry of `AllowedFullscreenApps` SHALL match each application whose process name contains the entry, ignoring case. The default entries are `firefox`, `foxit`, `explorer` and `translator`.

#### Scenario: Part of the name

- **GIVEN** the list is `["VLC"]` and a process named `vlc-player` fills the screen
- **WHEN** the user copies a word and presses Ctrl+Space
- **THEN** the pop-up appears

### Requirement: Exclusive full-screen games

While a game has the screen in exclusive full-screen mode, a lookup SHALL do nothing, whatever `AllowedFullscreenApps` contains.

#### Scenario: Listed game

- **GIVEN** a game runs in exclusive full-screen mode and its name is on the list
- **WHEN** the user presses Ctrl+Space
- **THEN** no pop-up appears

### Requirement: Presentation settings and Store apps

While Windows reports that presentation settings are on, or that a Store app is running, a lookup SHALL do nothing, whatever `AllowedFullscreenApps` contains.

#### Scenario: Presentation settings are on

- **GIVEN** Windows reports that presentation settings are on, and Firefox is in front
- **WHEN** the user presses Ctrl+Space
- **THEN** no pop-up appears, although `firefox` is on the default list

### Requirement: Placement at the cursor

A lookup SHALL place the pop-up on the screen the cursor is on, with its left edge at the cursor and its top edge a configurable distance below it, 25 pixels by default. If it would run past the bottom of that screen, it goes the same distance above the cursor instead, or to the top of that screen if there isn't quite enough room. If it would run past the right edge, it moves left until it fits.

#### Scenario: Room on all sides

- **GIVEN** a 1920 × 1080 screen at 100% scaling and a 650 × 500 pop-up
- **WHEN** a lookup starts with the cursor at 600, 300
- **THEN** the pop-up's top left corner is at 600, 325

#### Scenario: Cursor near the bottom

- **GIVEN** a 1920 × 1080 screen at 100% scaling and a 650 × 500 pop-up
- **WHEN** a lookup starts with the cursor at 600, 700
- **THEN** the pop-up's top left corner is at 600, 175, so that it ends 25 pixels above the cursor

#### Scenario: Not quite enough room above either

- **GIVEN** a 1280 × 720 screen at 100% scaling and a 640 × 347.5 pop-up
- **WHEN** a lookup starts with the cursor at 640, 360
- **THEN** the pop-up's top left corner is at 640, 0, and the pop-up ends above the cursor

#### Scenario: Cursor near the right edge

- **GIVEN** a 1920 × 1080 screen at 100% scaling and a 650 × 500 pop-up
- **WHEN** a lookup starts with the cursor at 1500, 300
- **THEN** the pop-up's top left corner is at 1270, 325

#### Scenario: Second screen on the right

- **GIVEN** two 1920 × 1080 screens side by side at 100% scaling, the left one primary, and a 650 × 500 pop-up
- **WHEN** a lookup starts with the cursor on the right screen, 580 pixels from its left edge and 300 from its top
- **THEN** the pop-up opens on the right screen, 580 pixels from its left edge and 325 from its top

### Requirement: Size limits

The pop-up SHALL open at a configurable size, 650 × 500 pixels by default, but no wider than half the screen the cursor is on, and no taller than half of what is left of that screen's height after subtracting the distance from the cursor.

#### Scenario: Small screen

- **GIVEN** a 1280 × 720 screen at 100% scaling and the default settings
- **WHEN** the pop-up opens
- **THEN** it is 640 pixels wide and 347.5 pixels tall

### Requirement: Staying in place

Searching from inside the pop-up SHALL leave the pop-up where it is.

#### Scenario: Trying another engine

- **GIVEN** the pop-up is open and shows Oxford's page
- **WHEN** the user clicks the Multitran button at the pop-up's right end
- **THEN** Multitran's page opens in the pop-up, which has not moved towards the cursor

### Requirement: Dismissal

The pop-up SHALL disappear when the user presses Esc, or when another window becomes active.

#### Scenario: Clicking back into the document

- **GIVEN** the pop-up is open over a document
- **WHEN** the user clicks in the document
- **THEN** the pop-up disappears
- **AND** the next Ctrl+Space opens it again
