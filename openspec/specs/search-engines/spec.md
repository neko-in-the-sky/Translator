# Search Engines Specification

## Purpose

Lookups are answered by online dictionaries and a translator, called engines. This covers which engines there are, which one a lookup uses, and which copied text each of them may be sent without asking the user first.

## Requirements

### Requirement: Engines offered

The pop-up SHALL offer a button for each of these engines, in this order: Oxford, Free Dictionary, Multitran, Google Translate, Urban Dictionary, Wiktionary English, Wiktionary Spanish and Wiktionary German.

#### Scenario: Spanish word

- **GIVEN** the search box holds "niño"
- **WHEN** the user clicks the Wiktionary Spanish button
- **THEN** the pop-up opens the English-language Wiktionary's page for "niño" at its Spanish section

#### Scenario: Foreign sentence

- **GIVEN** the search box holds "Das Haus ist groß."
- **WHEN** the user clicks the Google Translate button
- **THEN** Google Translate is asked to detect the language and translate the sentence into English

### Requirement: Current engine

Clicking an engine's button SHALL make that engine the current one, which lookups, Enter and the magnifier use from then on.

#### Scenario: Lookup after switching engines

- **GIVEN** Oxford is the current engine
- **WHEN** the user clicks the Multitran button, hides the pop-up, copies "house" and presses Ctrl+Space
- **THEN** Multitran is searched for "house"

### Requirement: Engine memory

Translator SHALL remember the engine of the latest search for its next start, whether the search came from a lookup, Enter, the magnifier or an engine's button. The confirmation page is not a search.

#### Scenario: Default setting changed after the first search

- **GIVEN** a new user with the default settings has looked up "house" with Ctrl+Space, and has never clicked an engine's button
- **WHEN** the user sets `DefaultSearchEngine` to "Multitran" and restarts Translator
- **THEN** Oxford is still the current engine

#### Scenario: Only the confirmation page was shown

- **GIVEN** a new user with the default settings has pressed Ctrl+Space once, which showed the confirmation page
- **WHEN** the user sets `DefaultSearchEngine` to "Multitran" and restarts Translator
- **THEN** Multitran is the current engine

### Requirement: Engine at startup

When Translator starts, the current engine SHALL be the one remembered from the last run. If none is remembered, or that engine is no longer offered, it is the `DefaultSearchEngine` setting, Oxford by default. If that setting names no engine, it is the first engine.

#### Scenario: Restart

- **GIVEN** the user last clicked Multitran
- **WHEN** Translator is closed and started again
- **THEN** Multitran is the current engine

#### Scenario: Remembered engine removed by an update

- **GIVEN** the remembered engine is SpanishDict, which is no longer offered, and `DefaultSearchEngine` is "Multitran"
- **WHEN** Translator starts
- **THEN** Multitran is the current engine

#### Scenario: Default engine misspelled

- **GIVEN** no engine is remembered and `DefaultSearchEngine` is "multitran", which differs from the engine's name in case
- **WHEN** Translator starts
- **THEN** Oxford, the first engine, is the current engine

#### Scenario: Damaged memory

- **GIVEN** the file that remembers the engine is not valid JSON
- **WHEN** Translator starts
- **THEN** it starts normally with the `DefaultSearchEngine` as the current engine

### Requirement: Text dictionaries accept at once

A lookup SHALL search a dictionary at once only for one to four groups of letters, joined by single spaces, hyphens, or straight or curly apostrophes. Wiktionary Spanish and Wiktionary German accept letters of any alphabet, and the other dictionaries only the English letters A to Z.

#### Scenario: Four words

- **GIVEN** Oxford is the current engine
- **WHEN** the user copies "one two three four" and presses Ctrl+Space
- **THEN** Oxford is searched at once

#### Scenario: Five words

- **GIVEN** Oxford is the current engine
- **WHEN** the user copies "one two three four five" and presses Ctrl+Space
- **THEN** the confirmation page is shown

#### Scenario: Hyphens and apostrophes separate groups

- **GIVEN** Free Dictionary is the current engine
- **WHEN** the user copies "mother-in-law" and presses Ctrl+Space
- **THEN** Free Dictionary is searched at once, because the text is three groups of letters

#### Scenario: Letters outside English

- **GIVEN** the clipboard holds "niño"
- **WHEN** the user presses Ctrl+Space
- **THEN** Wiktionary Spanish is searched at once if it is the current engine
- **AND** the confirmation page is shown if Oxford is the current engine

### Requirement: Text Google Translate accepts at once

A lookup SHALL search Google Translate at once for any single line of 1 to 200 characters that consists of letters, digits, spaces and punctuation, and for nothing else. The line must contain none of `# % & * / \ @ _ [ ] { }`, no symbol such as `$`, and no letter that touches a digit, directly or through punctuation.

#### Scenario: Sentence

- **GIVEN** Google Translate is the current engine
- **WHEN** the user copies "Where is the station? I have 3 cats." and presses Ctrl+Space
- **THEN** Google Translate is searched at once

#### Scenario: Length limit

- **GIVEN** Google Translate is the current engine
- **WHEN** the user copies the letter "a" repeated 201 times and presses Ctrl+Space
- **THEN** the confirmation page is shown, although 200 times would have been searched at once

#### Scenario: Password with digits

- **GIVEN** Google Translate is the current engine
- **WHEN** the user copies "Summer-2024!" and presses Ctrl+Space
- **THEN** the confirmation page is shown

#### Scenario: Link or email address

- **GIVEN** Google Translate is the current engine
- **WHEN** the user copies "https://example.com/page" or "someone@example.com" and presses Ctrl+Space
- **THEN** the confirmation page is shown

#### Scenario: Number or bare web address

- **GIVEN** Google Translate is the current engine
- **WHEN** the user copies "4111 1111 1111 1111" or "example.com" and presses Ctrl+Space
- **THEN** Google Translate is searched at once

#### Scenario: Password that passes for language

- **GIVEN** Google Translate is the current engine
- **WHEN** the user copies "hunter 2" or "correct-horse!" and presses Ctrl+Space
- **THEN** Google Translate is searched at once

### Requirement: Query sent intact

The engine SHALL receive the query as the user sees it, including letters of any alphabet and characters that have a special meaning in web addresses.

#### Scenario: Special characters

- **WHEN** the user searches Urban Dictionary for "hello & goodbye"
- **THEN** Urban Dictionary is asked for "hello & goodbye", not for "hello"
