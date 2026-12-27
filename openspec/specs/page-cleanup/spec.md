# Page Cleanup Specification

## Purpose

The pop-up is small, so it shows an engine's entry and little else of the engine's website. This covers blocking ads and trackers, hiding the site's own clutter, and how the maintainer learns that a site has changed. Each engine lists the parts of its pages to hide as CSS selectors.

## Requirements

### Requirement: Ad and tracker blocking

A page in the pop-up SHALL get no answer from a host on Translator's ad and tracker lists, or from any subdomain of a listed host.

#### Scenario: Subdomain of a listed host

- **GIVEN** `ads.example.com` is on a list
- **WHEN** a page requests something from `eu.ads.example.com`
- **THEN** the request is blocked

#### Scenario: Parent of a listed host

- **GIVEN** `ads.example.com` is on a list, and `example.com` is not
- **WHEN** a page requests something from `example.com`
- **THEN** the request goes through

#### Scenario: Host with a similar ending

- **GIVEN** `example.com` is on a list
- **WHEN** a page requests something from `notexample.com`
- **THEN** the request goes through

### Requirement: Hidden page parts

On an engine's pages, the pop-up SHALL hide the parts listed for that engine, such as the site's header, search bar and ad slots, so that they are never drawn.

#### Scenario: Oxford entry

- **WHEN** the pop-up shows an Oxford entry
- **THEN** the entry appears without the site's header, search bar, footer and ad boxes, and these don't flash up while the page loads

#### Scenario: Part added later

- **GIVEN** an engine's page is already showing
- **WHEN** the site adds another ad slot that matches one of the engine's selectors
- **THEN** the ad slot stays hidden

### Requirement: Cleanup scope

Page parts SHALL be hidden only on the host in the engine's address, with or without `www.`, and on its subdomains.

#### Scenario: Google's consent page

- **GIVEN** Google Translate hides the header and navigation of `translate.google.com`
- **WHEN** Google first shows its consent page on `consent.google.com`
- **THEN** that page is shown whole, so the user can answer it

### Requirement: Stale selector isolation

A selector that matches nothing on a page, or that is not valid CSS, SHALL NOT keep the engine's other selectors from working.

#### Scenario: Site drops its search bar

- **GIVEN** Oxford has removed the element that `#searchbar` refers to
- **WHEN** the pop-up shows an Oxford entry
- **THEN** the header and the other listed parts are still hidden

### Requirement: Stale selector warning

Translator SHALL log a warning that names the engine and the selector when a selector matches nothing on a loaded page or is not valid CSS, once per selector and problem in each run.

#### Scenario: Same problem on several pages

- **GIVEN** `#searchbar` no longer matches anything on Oxford's pages
- **WHEN** the user looks up ten words with Oxford
- **THEN** the log contains one warning about `#searchbar`
