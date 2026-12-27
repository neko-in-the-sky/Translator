# Spec extraction record: Translator

> Extracted from the code at `fcafabc` (branch `dotnet-10`, no uncommitted changes) on 2026-12-27. The specs are in `openspec/specs/`.
> This is a snapshot for review: its citations match that revision only, and quotes from `README.md`, ADR 0008 and the tests show them before the corrections of 2026-12-27. Delete it once the specs are reviewed.
>
> 🟢 the code does it and something shows it is meant · 🟡 the code does it, but the intent is assumed: **please confirm** · ⏳ decided by the owner, but **the code doesn't do it yet**

## 1. Questions for the owner

*Answers that would change a spec, most important first.*

1. *Answered on 2026-12-27: no, keep the code.* If a user never clicks an engine button, should changing `DefaultSearchEngine` still work? Any search is remembered, so the setting applies only until the first one. Now specified in `search-engines`, "Engine memory". The README is corrected.
2. *Answered on 2026-12-27: yes, keep the code.* May Google Translate be sent a copied number or web address without asking? The first answer was to ask first, and the owner changed it the same day. This also covers passwords such as `hunter 2` and `correct-horse!`. Specified in `search-engines`, "Text Google Translate accepts at once", and the README is corrected.
3. *Answered on 2026-12-27: on the cursor's screen.* On a second monitor, should the pop-up open next to the cursor there? Specified in `popup-window`, "Placement at the cursor" and "Size limits". The code doesn't do it yet.
4. *Answered on 2026-12-27: yes, keep the code.* Should an exclusive full-screen game stay blocked even when it is on `AllowedFullscreenApps`? Specified in `popup-window`, "Exclusive full-screen games", and added to the README.
5. *Answered on 2026-12-27: yes, keep the code.* Should lookups also be refused whenever Windows reports presentation settings, or a running Store app? Specified in `popup-window`, "Presentation settings and Store apps", and added to the README.
6. *Answered on 2026-12-27: no, start in English.* Should a `Culture` other than `en-US` and `ru-RU` stop startup? Specified in `user-settings`, "Interface language", and the README is corrected.
7. *Answered on 2026-12-27: yes, keep the code.* Is the pop-up meant to be capped at half the screen? Specified in `popup-window`, "Size limits".

## 2. What is core, and why

*Someone reading on Windows copies a word or phrase and sees its dictionary entry next to the cursor, without leaving what they were doing.* The choice of core is confirmed by the user, who asked for `user-settings` to be added to the first four.

| Capability | Class | Why | Where in the code |
|---|---|---|---|
| lookup | core | The product exists for this. Sending the wrong text to a website would cost trust | `Translator/MainWindowViewModel.cs`, `Translator/HotkeyManager.cs` |
| search-engines | core | Decides who answers, and what may be sent without asking | `Translator/MainWindowViewModel.cs`, `Translator/AppState.cs`, `Translator/appsettings.json` |
| popup-window | core | "Next to the cursor, and gone again" is what sets it apart from a browser tab | `Translator/PopupSizeLocationProvider.cs`, `Translator/NotificationStateChecker.cs`, `Translator/MainWindow.xaml.cs` |
| page-cleanup | core | A small window is usable only without the site's clutter and ads | `Translator/Blocklist/`, `Translator/PageFilterScript.cs`, `Translator/js/page_filter.js` |
| user-settings | core | Chosen by the user: a file format that people write by hand, and that must survive updates | `Translator/Configuration/UserSettingsFile.cs` |
| Installer and updates | supporting | Another way of delivering the same product | `installer/Translator.iss`, `build/` |
| Interface languages | supporting | English and Russian texts of the same product | `Translator/Properties/` |
| Toolbar styling | supporting | Could look different, and the product would be the same | `Translator/Styles/Popup.xaml`, `Translator/AccentColor.cs`, `Translator/WindowCorners.cs` |
| Tray menu shortcuts | supporting | Open folders that can also be opened in Explorer | `Translator/MainWindow.xaml.cs` |
| Logging, error dialog, host setup | generic | Any desktop product has it | `Translator/App.xaml.cs`, `Translator/Logging/` |

## 3. Evidence

*One table per spec, one row per requirement, using its exact name.*

### lookup

| Requirement | Conf. | Code that does it | Sign that it is meant |
|---|---|---|---|
| Lookup trigger | 🟢 | `Translator/HotkeyManager.cs:14-15`, `Translator/HotkeyManager.cs:59-60`, `Translator/MainWindowViewModel.cs:83`, tray `Translator/MainWindow.xaml.cs:239-242` | `README.md:35`, `README.md:39` |
| Query text | 🟢 | `Translator/MainWindowViewModel.cs:136`, `Translator/MainWindowViewModel.cs:111`, editable `Translator/MainWindow.xaml:75-82` | an explicit `Trim()`; "Re-run the current query" `README.md:38` |
| Confirmation before sending | 🟢 | `Translator/MainWindowViewModel.cs:113-126`, a page without an address `Translator/MainWindow.xaml.cs:101-109` | `README.md:54-56`; `docs/adr/0008-last-engine.md:11-12`; text of the page `Translator/Properties/Resources.resx:148-150` |
| Explicit search | 🟢 | Enter `Translator/MainWindow.xaml.cs:293-299`, magnifier `Translator/Styles/Popup.xaml:196-200`, buttons `Translator/MainWindow.xaml:100-105`, no check on the way `Translator/MainWindowViewModel.cs:270-276` | "If you are really sure..., press a button" `Translator/Properties/Resources.resx:149` |

### search-engines

| Requirement | Conf. | Code that does it | Sign that it is meant |
|---|---|---|---|
| Engines offered | 🟢 | names `Translator/appsettings.json:29`, `Translator/appsettings.json:36`, `Translator/appsettings.json:43`, `Translator/appsettings.json:50-51`, `Translator/appsettings.json:57`, `Translator/appsettings.json:64`, `Translator/appsettings.json:71-72`, `Translator/appsettings.json:78`, order `Translator/MainWindowViewModel.cs:52-57` | `docs/adr/0007-wiktionary-and-google-translate.md:14-19` |
| Current engine | 🟢 | `Translator/MainWindowViewModel.cs:155-163` | `docs/adr/0008-last-engine.md:16-19`; asserted in `Translator.Tests/MainWindowViewModelTests.cs:114-124` |
| Engine memory | 🟢 | on every search `Translator/MainWindowViewModel.cs:155-163`, saved `Translator/AppState.cs:44-53`; the confirmation page doesn't pass through it `Translator/MainWindowViewModel.cs:117-126` | confirmed by the owner, question 1; "applies on the first run" `docs/adr/0008-last-engine.md:29-30` |
| Engine at startup | 🟢 | `Translator/MainWindowViewModel.cs:60-79`, damaged file `Translator/AppState.cs:62-75`, default `Translator/appsettings.json:86` | asserted in `Translator.Tests/MainWindowViewModelTests.cs:65-72`, `Translator.Tests/MainWindowViewModelTests.cs:127-145`, `Translator.Tests/AppStateTests.cs:43-54` |
| Text dictionaries accept at once | 🟢 | English letters `Translator/appsettings.json:33`, the same in `Translator/appsettings.json:40`, `Translator/appsettings.json:47`, `Translator/appsettings.json:61`, `Translator/appsettings.json:68`; all letters `Translator/appsettings.json:75`, `Translator/appsettings.json:82`; decision `Translator/MainWindowViewModel.cs:261` | asserted in `Translator.Tests/AutoSearchRegexTests.cs:33-47`, `Translator.Tests/AutoSearchRegexTests.cs:65-68` |
| Text Google Translate accepts at once | 🟢 | `Translator/appsettings.json:54` | asserted in `Translator.Tests/AutoSearchRegexTests.cs:48-58`, `Translator.Tests/AutoSearchRegexTests.cs:69-102`; reasons in `docs/adr/0008-last-engine.md:40-43`; numbers, bare web addresses and the passwords that pass confirmed by the owner, question 2 |
| Query sent intact | 🟢 | `Translator/MainWindowViewModel.cs:263-264` | asserted in `Translator.Tests/NavigationButtonViewModelTests.cs:27-53` |

### popup-window

| Requirement | Conf. | Code that does it | Sign that it is meant |
|---|---|---|---|
| Full-screen suppression | 🟢 | `Translator/MainWindowViewModel.cs:99-103`, `Translator/NotificationStateChecker.cs:69-78`, `Translator/NotificationStateChecker.cs:106-116` | `README.md:45-46` |
| Allow-list matching | 🟢 | `Translator/NotificationStateChecker.cs:107`, defaults `Translator/appsettings.json:87-92` | `README.md:83` |
| Exclusive full-screen games | 🟢 | `Translator/NotificationStateChecker.cs:74-75` | confirmed by the owner, question 4 |
| Presentation settings and Store apps | 🟢 | only the named states are let through `Translator/NotificationStateChecker.cs:69-85`, the two states `Translator/NotificationStateChecker.cs:145-148`, `Translator/NotificationStateChecker.cs:163-166` | confirmed by the owner, question 5 |
| Placement at the cursor | 🟢 ⏳ | done for the primary screen `Translator/PopupSizeLocationProvider.cs:31-45`, on each lookup `Translator/MainWindow.xaml.cs:95-98`, default `Translator/appsettings.json:97`; not yet for others `Translator/PopupSizeLocationProvider.cs:47-49` | "next to the cursor" `README.md:7`; setting `README.md:84`; other screens decided by the owner, question 3 |
| Size limits | 🟢 ⏳ | done for the primary screen `Translator/PopupSizeLocationProvider.cs:23-29`, applied `Translator/MainWindow.xaml.cs:160-164`, defaults `Translator/appsettings.json:95-96`; not yet for others `Translator/PopupSizeLocationProvider.cs:47-49` | the setting is documented in `README.md:84`, other screens follow from question 3; the two limits confirmed by the owner, question 7 |
| Staying in place | 🟢 | `Translator/MainWindow.xaml.cs:95-98`, `Translator/MainWindowViewModel.cs:275` | a flag made for this; asserted in `Translator.Tests/NavigationButtonViewModelTests.cs:64-73` |
| Dismissal | 🟢 | `Translator/MainWindow.xaml.cs:221-232` | `README.md:37` |

### page-cleanup

| Requirement | Conf. | Code that does it | Sign that it is meant |
|---|---|---|---|
| Ad and tracker blocking | 🟢 | `Translator/Blocklist/BlocklistManager.cs:43-72`, for each request `Translator/MainWindow.xaml.cs:124-136` | asserted in `Translator.Tests/BlocklistManagerTests.cs:98-103`, `Translator.Tests/BlocklistManagerTests.cs:138-170` |
| Hidden page parts | 🟢 | `Translator/js/page_filter.js:44-49`, registered before any page loads `Translator/MainWindow.xaml.cs:145`, `Translator/MainWindow.xaml.cs:192-196`, Oxford's list `Translator/appsettings.json:32` | `docs/adr/0006-page-filter.md:29-36` |
| Cleanup scope | 🟢 | `Translator/js/page_filter.js:13-17`, `Translator/WebHelpers.cs:11-15` | `docs/adr/0007-wiktionary-and-google-translate.md:25-30`; asserted in `Translator.Tests/PageFilterScriptTests.cs:33-39` |
| Stale selector isolation | 🟢 | `Translator/js/page_filter.js:29-48` | `docs/adr/0006-page-filter.md:38-40` |
| Stale selector warning | 🟢 | `Translator/js/page_filter.js:35-37`, `Translator/js/page_filter.js:51-58`, once `Translator/PageFilterReports.cs:52-59` | asserted in `Translator.Tests/PageFilterReportsTests.cs:20-49` |

### user-settings

| Requirement | Conf. | Code that does it | Sign that it is meant |
|---|---|---|---|
| Overridable settings | 🟢 | `Translator/Configuration/UserSettings.cs:9-15`, `Translator/Configuration/UserSettingsFile.cs:91-103`, at startup only `Translator/Configuration/UserSettingsFile.cs:64-66`, interface language `Translator/App.xaml.cs:71-72` | `docs/adr/0001-user-settings-file.md:14-17`; asserted in `Translator.Tests/UserSettingsFileTests.cs:153-178` |
| Interface language | 🟢 | `Translator/App.xaml.cs:71-72`, a refused value `Translator/App.xaml.cs:74-78`; the only translation is `Translator/Properties/Resources.ru-RU.resx`, and .NET falls back to the English texts | confirmed by the owner, question 6 |
| Defaults for omitted settings | 🟢 | `Translator/Configuration/UserSettingsFile.cs:91`, applied over the defaults `Translator/App.xaml.cs:60-62` | asserted in `Translator.Tests/UserSettingsFileTests.cs:106-114`, `Translator.Tests/UserSettingsFileTests.cs:145-151` |
| List replacement | 🟢 | `Translator/Configuration/UserSettingsFile.cs:80-91` | asserted in `Translator.Tests/UserSettingsFileTests.cs:116-143`; `README.md:86-87` |
| Starter file | 🟢 | `Translator/Configuration/UserSettingsFile.cs:19-31`, `Translator/Configuration/UserSettingsFile.cs:38-57` | asserted in `Translator.Tests/UserSettingsFileTests.cs:192-213`, `Translator.Tests/UserSettingsFileTests.cs:227-240` |
| Preserved user file | 🟢 | `Translator/Configuration/UserSettingsFile.cs:40-43`; the installer writes and deletes program files only `installer/Translator.iss:65-66`, `installer/Translator.iss:80-82` | `README.md:63-64`; asserted in `Translator.Tests/UserSettingsFileTests.cs:215-225`; installer test `build/Test-Installer.ps1:146` |
| Malformed file | 🟢 | `Translator/Configuration/UserSettingsFile.cs:64-66`, error `Translator/App.xaml.cs:57-59`, `Translator/App.xaml.cs:74-78` | asserted in `Translator.Tests/UserSettingsFileTests.cs:242-266`; `README.md:91-93` |

## 4. Conflicts and suspected defects

*Where code, tests, docs or two code paths disagree. The code was not changed.*

| What | Source A | Source B | What the spec says meanwhile |
|---|---|---|---|
| **Settled: the code is right, README corrected.** Any search remembers the engine, not just a click, so `DefaultSearchEngine` applies only until the first search | Remembered on every search: `Translator/MainWindowViewModel.cs:157-160`, `Translator/AppState.cs:44-53` | "Until you click one, it's `DefaultSearchEngine`" `README.md:48-49`; "until you click another one" `README.md:81`. Incomplete rather than wrong: the ADR names only the click `docs/adr/0008-last-engine.md:18` | Any search is remembered: "Engine memory" |
| **Settled: the code is right, README corrected.** Google Translate gets numbers, bare web addresses and some passwords without the confirmation page | The pattern refuses only a digit next to a letter, and a listed character `Translator/appsettings.json:54`. Run against the shipped pattern: `4111 1111 1111 1111`, `123456`, `2024`, `example.com`, `hunter 2` and `correct-horse!` all pass | "a copied password, link or email address always gets the confirmation page, unless it's made of letters only" `README.md:58-59`. The ADR also promised more than the pattern does, and now has a note: `docs/adr/0008-last-engine.md:40`, `docs/adr/0008-last-engine.md:57-58`. A test comment promised the same, and is corrected: `Translator.Tests/AutoSearchRegexTests.cs:79` | What the code does: "Text Google Translate accepts at once" |
| **Defect, confirmed.** The pop-up is fitted to the primary screen even if the cursor is on another one | `Translator/PopupSizeLocationProvider.cs:33`, `Translator/PopupSizeLocationProvider.cs:47-49` | "next to the cursor" `README.md:7` | The cursor's screen: "Placement at the cursor" |
| **Suspected defect.** The first lookup after a start is placed before the pop-up gets its real size, as if it were 650 × 500. With other settings or a small screen it can overlap the edge, or sit too far above the cursor | Placed first, sized second: `Translator/MainWindow.xaml.cs:97-100`; initial size `Translator/MainWindow.xaml:12-13` | Later lookups use the real size | States the intended placement, which holds from the second lookup on |
| An allowed game in exclusive full-screen mode is blocked anyway | `Translator/NotificationStateChecker.cs:74-75` | "suppressed unless that application is allow-listed" `README.md:45-46` | What the code does. README corrected |
| Presentation settings, a locked screen and a running Store app all block lookups | They fall through to a refusal `Translator/NotificationStateChecker.cs:69-85` | The README names only full-screen applications `README.md:45-46` | What the code does, except the locked screen, where nobody can press the hotkey. README corrected |
| An unknown `Culture` doesn't always stop startup | `Translator/App.xaml.cs:71-72`. Run on .NET 10: `xx-XX` and `ru_RU` are accepted, `russian` is refused | "an unknown `Culture`, shows an error" `README.md:91-92` | What the code does: "Interface language". README corrected |
| Enter searches with the current engine, not the default one | `Translator/MainWindow.xaml.cs:297`, `docs/adr/0008-last-engine.md:16-18` | "Search with the default engine" `README.md:36` | The current engine. README corrected |
| "Up to four words" is really four groups of letters: "don't give up now" is held back, because the apostrophe splits "don't" | `Translator/appsettings.json:33` | `docs/adr/0008-last-engine.md:36`, `Translator.Tests/AutoSearchRegexTests.cs:66` | Four groups, as the code does |
| The tray's Translate passes "not from the hotkey", but nothing reads it: the pop-up opens at the cursor either way | `Translator/MainWindow.xaml.cs:241` | `Translator/MainWindowViewModel.cs:97-125` | Placement applies to each lookup, whatever started it |
| The README's picture is older than the current engines: it shows seven buttons, and there are eight | `README.md:10` | `docs/adr/0007-wiktionary-and-google-translate.md:14-16` | Eight. The picture text no longer gives a number; the picture itself still needs replacing |
| The README calls the window always-on-top; it is only brought to the front, and hides when it loses focus | `README.md:7` | `Translator/MainWindow.xaml.cs:166-168` | Says only that it hides. README corrected |

## 5. Left out

*Behaviour that was seen and not specified. Add a spec when a change touches it.*

| What | Where | Why it was left out |
|---|---|---|
| Notice at startup that Ctrl+Space was registered, or is taken by another program. Lookups from the tray still work then | `Translator/HotkeyManager.cs:59-65` | Supporting |
| A clipboard that another program keeps locked: three tries, then the lookup ends without a message | `Translator/MainWindowViewModel.cs:130-153` | Detail; no sign that the silence is meant |
| Highlight on the engine whose page is showing, none on the confirmation page | `Translator/MainWindowViewModel.cs:120`, `Translator/MainWindowViewModel.cs:161` | Styling (ADR 0005) |
| Clear button, placeholder, tooltips, focus in the search box, accent colour, rounded corners | `Translator/Styles/Popup.xaml`, `Translator/MainWindow.xaml.cs:59-78` | Styling (ADRs 0004 and 0005) |
| Blank page before each search and when the pop-up hides | `Translator/MainWindow.xaml.cs:103`, `Translator/MainWindow.xaml.cs:176` | Detail; ADR 0005 treats it as a flaw to live with |
| The exact selectors of each engine, and the contents of the block lists | `Translator/appsettings.json`, `Translator/Blocklist/` | Data that changes with the sites |
| Users' own hosts in `Blocklist/my.txt`, overwritten by each update | `Translator/Blocklist/BlocklistManager.cs:26-39`, `docs/adr/0003-installer.md:80` | Known gap: not in the README, and set aside in ADR 0001 |
| Messages from pages are checked and shortened before they are logged | `Translator/PageFilterReports.cs:29-60` | Security detail, covered by `CLAUDE.md` |
| Pages are shown unfiltered if the page filter can't be registered | `Translator/MainWindow.xaml.cs:143-154` | Detail |
| A product without any engines doesn't start | `Translator/MainWindowViewModel.cs:45-49` | Can't happen in a release: users can't change the engines |
| Tray menu items for the install, settings and logs folders, and Exit | `Translator/MainWindow.xaml.cs:234-291` | Supporting |
| Two copies running at once: not prevented, and the second can't get Ctrl+Space | `docs/adr/0003-installer.md:81-82` | Known and accepted in ADR 0003 |
| Russian and English interface texts | `Translator/Properties/Resources.ru-RU.resx` | Supporting |
| Log files: a new one each day or at 10 MB, 10 kept | `Translator/appsettings.json:13-22` | Generic |
| Setup, portable zip, start with Windows, check for WebView2, uninstalling | `installer/Translator.iss`, `build/` | Supporting (ADR 0003) |

## 6. Scope and method

- Read in full: the app's C# code for the five capabilities, `appsettings.json`, `page_filter.js`, `MainWindow.xaml`, `installer/Translator.iss`, `README.md`, ADRs 0001, 0003 and 0005 to 0008, and the tests for lookup, engines, blocking, page filter and settings.
- Skimmed: `Popup.xaml`, the resource files, `Test-Installer.ps1`, the commit history. Searched only: `Build-Release.ps1`, the block lists (no engine's own host is on them). Not opened: `AccentColor.cs`, `WindowCorners.cs`, the workflows, `LoggingTests.cs`, ADRs 0002, 0004 and 0009.
- Tests: read, not run. The product itself was not run either, so what depends on Windows or WebView2 (Esc while the page has focus, which requests WebView2 reports for blocking, page parts never flashing up) is taken from the code and the ADRs. A scratch program outside the repository ran the shipped patterns and .NET's culture lookup on the examples in section 4.
- Checks: `check_specs.py` passes with 0 errors and 0 warnings, and `openspec validate --specs --strict` passes for all 5 specs. Every requirement was then compared with the lines cited for it.
