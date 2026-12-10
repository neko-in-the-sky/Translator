# Spec: move from .NET 8 to .NET 10

## Objective

.NET 8 support ended on 2026-11-10. Releases are self-contained, so each one ships its own copy of
the runtime. On .NET 8 that copy no longer receives security fixes. .NET 10 is the current LTS and
is supported until November 2028.

After this change, the app and its tests target .NET 10, CI builds with the .NET 10 SDK, and the
zip and the installer ship a .NET 10 runtime. The app behaves exactly as before.

**Acceptance criteria**

1. Both projects target `net10.0-windows10.0.17763.0`.
2. Debug and Release builds pass with no warnings (Debug treats warnings as errors), and every test
   passes.
3. `build/Build-Release.ps1` produces the zip and the installer. The publish output contains the
   files that the script checks, and its runtime is 10.0.x.
4. `dotnet list package --vulnerable --include-transitive` reports nothing. Today it reports
   System.Text.Json 8.0.0 and System.Drawing.Common 4.7.0.
5. Installing over a .NET 8 build keeps the user's settings, last engine, logs and WebView2 data.

## Changes

| File | Change |
|---|---|
| `Translator/Translator.csproj` | TFM `net8.0-…` to `net10.0-windows10.0.17763.0`. Package updates (below) |
| `Translator.Tests/Translator.Tests.csproj` | Same TFM, and its comment updated. It must match the app |
| `.github/workflows/build.yml`, `release.yml` | `dotnet-version: '8.0.x'` to `'10.0.x'` (three places) |
| `installer/Translator.iss` | The comment above `MinVersion` names the new TFM. `MinVersion` itself stays, because .NET 10 still supports Windows 10 1809 |
| `docs/adr/0009-dotnet-10.md` | New ADR recording the decision. This spec is deleted once that ADR exists, as with the earlier specs |

### Packages

The packages whose major version follows .NET move to their 10.x line. They don't move to 11.x,
because .NET 11 is a short-term release and those packages are built against it.

| Package | Now | After |
|---|---|---|
| Microsoft.Extensions.Hosting | 8.0.0 | 10.0.16 |
| Serilog.Extensions.Hosting | 8.0.0 | 10.0.0 |
| Serilog.Settings.Configuration | 8.0.0 | 10.0.1 |
| Serilog.Sinks.Console, Serilog.Sinks.File | 5.0.1, 5.0.0 | The newest versions that restore cleanly with the above |

These updates also move Serilog itself from 3.1 to 4.x. The appsettings.json format is unchanged in
4.x, and `LoggingTests` covers the parts the app depends on.

The 10.x Microsoft.Extensions packages no longer pull in the System.Text.Json package on .NET 10,
which clears that advisory. System.Drawing.Common 4.7.0 comes from Microsoft.Toolkit.Uwp.Notifications.
The .NET 10 SDK drops packages that the framework already provides, which should clear it too. If
it doesn't, I'll add a direct reference to a patched System.Drawing.Common rather than replace the
notifications package in this change.

## Not in this change

- The WebView2 SDK (1.0.2210.55). The Runtime is evergreen, so the SDK version only limits which
  APIs the app can call.
- Replacing the deprecated Microsoft.Toolkit.Uwp.Notifications.
- The test packages (xunit, the runner, the Test SDK), unless they fail on .NET 10.
- `global.json`. With the .NET 10 SDK installed, it's already the one used by default, and CI
  installs it explicitly.
- Any .NET 9 or 10 features, such as WPF's `ThemeMode` (ADRs 0004 and 0005 turned it down for its
  own reasons).
- The security review's other findings.

## Risks

- **New analyzer warnings or obsoletions.** Debug builds treat warnings as errors, so these will
  show up straight away. I'll fix them in code, not suppress them, unless a fix would change
  behaviour.
- **WPF and runtime behaviour changes from .NET 9 and 10.** I'll check the breaking-change lists
  for the APIs the app uses: the clipboard (`Clipboard.GetText`), the tray icon, toasts, the
  `HwndSource` hotkey hook, `File.Move` with overwrite, and configuration binding of arrays (ADR 0001
  relies on how `Bind` merges arrays, and `UserSettingsFileTests` covers it).
- **Size of the release.** A self-contained .NET 10 publish may be a few MB larger or smaller. I'll
  report the sizes. No action unless the change is large.

## Verification

Automated, by me:

1. `dotnet build` in Debug and Release, then `dotnet test` in both.
2. `build/Build-Release.ps1 -Version 0.0.0`, then `build/Test-Installer.ps1` on the result.
3. Check the runtime version in the publish output, and the vulnerable-package report.

By hand, by you, with the installed build (nothing is pushed until you've checked it):

1. Install over your current install. The last engine and your settings are still there.
2. Lookups by hotkey, by the tray's Translate item, and by Enter. Each engine's button, with its page
   filter applied and its ads blocked.
3. A text that fails auto-search shows the info page.
4. The tray's folder items open the program, settings and logs folders. The log has today's entries.
5. Uninstall and reinstall.
