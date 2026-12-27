# Lookup Specification

## Purpose

Someone reading or writing on Windows copies a word or phrase and sees its dictionary entry without leaving what they were doing. This covers how a lookup starts, what text it takes, and when Translator asks before it sends that text to a website.

## Requirements

### Requirement: Lookup trigger

Translator SHALL look up the clipboard text when the user presses Ctrl+Space in any application, or chooses Translate from the tray icon's menu.

#### Scenario: Word copied from another application

- **GIVEN** Oxford is the current engine and "house" has been copied in a text editor
- **WHEN** the user presses Ctrl+Space
- **THEN** the pop-up opens and shows Oxford's page for "house"

#### Scenario: Lookup from the tray

- **GIVEN** Oxford is the current engine and "house" is on the clipboard
- **WHEN** the user chooses Translate from the tray icon's menu
- **THEN** the pop-up opens and shows Oxford's page for "house"

### Requirement: Query text

Each lookup SHALL replace the text in the search box with the clipboard text, without the whitespace around it. The user can edit it there.

#### Scenario: Copied with stray whitespace

- **GIVEN** Oxford is the current engine
- **WHEN** the user copies " house" followed by a line break, and presses Ctrl+Space
- **THEN** the search box holds "house"
- **AND** Oxford is searched at once

### Requirement: Confirmation before sending

When the current engine does not accept the clipboard text for an automatic search, the lookup SHALL show a confirmation page and send the text to no website until the user searches for it explicitly.

#### Scenario: Copied paragraph

- **GIVEN** Oxford is the current engine and a paragraph of text is on the clipboard
- **WHEN** the user presses Ctrl+Space
- **THEN** the pop-up opens with the paragraph in the search box and the confirmation page below it
- **AND** nothing has been sent to Oxford

#### Scenario: No text on the clipboard

- **GIVEN** the clipboard is empty or holds only a picture
- **WHEN** the user presses Ctrl+Space
- **THEN** the pop-up opens with an empty search box and the confirmation page

### Requirement: Explicit search

When the user presses Enter in the search box, or clicks the magnifier or an engine's button, Translator SHALL search for the text in the search box, even if that text would not be accepted for an automatic search.

#### Scenario: Confirming a text that was held back

- **GIVEN** the confirmation page is showing, with "one two three four five" in the search box
- **WHEN** the user clicks the Oxford button
- **THEN** Oxford is searched for "one two three four five"

#### Scenario: Corrected query

- **GIVEN** the pop-up shows Oxford's page for "hose"
- **WHEN** the user changes the search box to "house" and presses Enter
- **THEN** Oxford is searched for "house"
