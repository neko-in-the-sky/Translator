# Project Instructions

Translator is a tray-resident pop-up dictionary for Windows. Ctrl+Space reads the clipboard and
shows the word in a WebView2 pop-up next to the cursor. Users read README.md. Design decisions
are in `docs/adr/`.

## Tech Stack

- C# / WPF on .NET 10 (`net10.0-windows10.0.17763.0`, both projects). No `global.json`.
- Generic Host (`Microsoft.Extensions.Hosting`) for DI, options and logging. Serilog writes to
  the console and to `%LOCALAPPDATA%\Translator\Logs`.
- WebView2 for pages, Hardcodet.NotifyIcon.Wpf for the tray, Microsoft.Toolkit.Uwp.Notifications
  for toasts.
- xUnit 2 for tests. Inno Setup for the installer.

## Build, Test, Release

- Build: `dotnet build Translator.sln`. Debug treats warnings as errors.
- Test: `dotnet test Translator.sln`. CI runs Debug and Release.
- Release payload (zip and installer; needs Inno Setup 6 or 7):
  `powershell -NoProfile -File build/Build-Release.ps1 -Version 1.2.0`. Output goes to `artifacts/`.
- Installer smoke test: `build/Test-Installer.ps1 -Setup artifacts/Translator-<v>-win-x64-setup.exe`.
  It refuses to run if Translator is already installed for this user.
- Releases come from `v*` tags (`.github/workflows/release.yml`).

## Project Structure

- `Translator/App.xaml.cs`: host setup, DI registrations (all singletons), user settings loading.
- `Translator/MainWindow.xaml.cs`: the pop-up. WebView2 setup, request blocking, page filter
  registration, show and hide, tray menu.
- `Translator/MainWindowViewModel.cs`: clipboard read, auto-search check, engine buttons
  (`NavigationButtonViewModel`), current engine.
- `Translator/appsettings.json`: search engines (URL template, icon, `Hide` selectors,
  `AutoSearchRegex`) and the `UserSettings` defaults.
- `Translator/Configuration/`: options types. `UserSettingsFile` merges
  `%APPDATA%\Translator\usersettings.json`. Only the four `UserSettings` keys can be overridden.
- `Translator/AppState.cs`: what the app remembers (last engine) in
  `%LOCALAPPDATA%\Translator\state.json`. The app never writes to usersettings.json.
- `Translator/js/page_filter.js` + `PageFilterScript` + `PageFilterReports`: hides page parts
  with CSS and logs selectors that stop matching.
- `Translator/Blocklist/`: ad and tracker host lists and `BlocklistManager`.
- `Translator/Properties/Resources*.resx`: UI strings, `en-US` and `ru-RU`.
- `installer/Translator.iss`, `build/`: installer and release scripts.

## Code Style

- File-scoped namespaces, `_camelCase` private fields, constructor injection.
- The app project has nullable reference types off; the test project has them on.
- Classes that touch files take the path as a constructor parameter (see `AppState`,
  `PageFilterScript`), so tests can pass a temporary path or a minimal template.
- Data that isn't essential (state, page filter) logs a warning and carries on. Broken user
  settings stop startup with an error that names the file.
- Treat anything a page posts (web messages) as hostile. Validate it and truncate it before
  logging.
- Comments explain why, not what.
- New user-facing strings go in both `Resources.resx` and `Resources.ru-RU.resx`.

## Testing

- One test class per production class: `Translator.Tests/<Class>Tests.cs`.
- Test names follow `Member_Condition_Result`, for example `LastSearchEngine_NoFile_IsNull`.
- `using System.IO;` must be explicit in tests: WPF projects drop it from the implicit usings.
- A test class that needs files creates a unique temp directory and deletes it in `Dispose`.

## Conventions

- Work on a feature branch and merge into `main` through a PR with a merge commit.
- Before writing code, commit a spec (`SPEC-<topic>.md`) and agree on it. When the work is done,
  replace the spec with an ADR in `docs/adr/NNNN-<topic>.md` (Status, Date, Context, Decision,
  Alternatives rejected, Consequences). The ADR names the commit that had the spec.
- Don't rewrite an accepted ADR. When a later one changes part of it, add a bullet to the older one's
  Consequences that names the newer ADR: `**Note, YYYY-MM-DD:** ...`. If the whole decision is
  replaced, set its Status to `Superseded by ADR NNNN` instead.
- Commit subjects are imperative and in sentence case, with no prefix or trailing period. The
  body explains why.
- Don't push or open a PR until the change has been checked by hand in the running app.
