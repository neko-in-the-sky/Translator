# User Settings Specification

## Purpose

Users adjust Translator in a file of their own, `%APPDATA%\Translator\usersettings.json`, which survives every update. This covers what the file can change, how it combines with the defaults, and what happens when it contains a mistake.

## Requirements

### Requirement: Overridable settings

At startup, Translator SHALL take four settings from the user settings file: `DefaultSearchEngine`, `Culture`, `AllowedFullscreenApps` and `Popup`. It ignores the file's other keys and names them in a log warning.

#### Scenario: Setting the language

- **GIVEN** the file contains `{ "Culture": "ru-RU" }`
- **WHEN** Translator starts
- **THEN** its interface is in Russian

#### Scenario: Attempt to add an engine

- **GIVEN** the file contains a `SearchEngines` list
- **WHEN** Translator starts
- **THEN** it starts normally with the engines that came with the release
- **AND** the log contains a warning that names `SearchEngines`

### Requirement: Interface language

The interface SHALL be in Russian when `Culture` is `ru-RU`, and in English for any other language code. A value that can't be a language code, such as `russian`, stops startup with an error.

#### Scenario: Language without a translation

- **GIVEN** the file contains `{ "Culture": "fr-FR" }`
- **WHEN** Translator starts
- **THEN** it starts normally with its interface in English

### Requirement: Defaults for omitted settings

A setting that the file leaves out SHALL keep its default. Inside `Popup`, this applies to `DefaultWidth`, `DefaultHeight` and `VerticalOffsetFromCursor` separately.

#### Scenario: Only the width is set

- **GIVEN** the file contains `{ "Popup": { "DefaultWidth": 800 } }`
- **WHEN** Translator starts
- **THEN** the pop-up's configured width is 800, its height stays 500 and its distance from the cursor stays 25

### Requirement: List replacement

A list in the file SHALL replace the whole default list, even if the file's list is empty.

#### Scenario: Shorter list

- **GIVEN** the file contains `{ "AllowedFullscreenApps": ["chrome"] }`
- **WHEN** Translator starts
- **THEN** the pop-up may appear over a full-screen Chrome, but no longer over a full-screen Firefox

#### Scenario: Empty list

- **GIVEN** the file contains `{ "AllowedFullscreenApps": [] }`
- **WHEN** Translator starts
- **THEN** no application is on the list

### Requirement: Starter file

If the user settings file doesn't exist when Translator starts, Translator SHALL create one that explains its use and changes no setting. If it can't create the file, it starts with the defaults.

#### Scenario: First run

- **GIVEN** a user who has never run Translator
- **WHEN** Translator starts
- **THEN** the file exists, with comments that explain it
- **AND** all settings have their defaults

### Requirement: Preserved user file

An existing user settings file SHALL stay exactly as the user left it when Translator runs, is updated or is uninstalled.

#### Scenario: Update

- **GIVEN** the file contains `{ "Culture": "ru-RU" }`
- **WHEN** the user installs a new version and starts it
- **THEN** the file is unchanged and the interface is still in Russian

### Requirement: Malformed file

If the user settings file is not valid JSON, Translator SHALL show an error that names the file instead of starting. Comments and trailing commas are allowed.

#### Scenario: Missing brace

- **GIVEN** the file contains `{ "Culture": "ru-RU"` without the closing brace
- **WHEN** the user starts Translator
- **THEN** an error message with the file's path appears, and Translator doesn't start

#### Scenario: Comments and a trailing comma

- **GIVEN** the file contains comments, and a comma after its last setting
- **WHEN** Translator starts
- **THEN** it starts normally with the file's settings
