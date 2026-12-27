# 10. The pop-up opens on the screen the cursor is on

- **Status:** Accepted
- **Date:** 2026-12-27

## Context

The pop-up was placed and sized as if the primary screen were the only one. With the cursor on a
second screen to the right, it opened at the right edge of the primary screen. The same calculation
had two more defects:

- The pop-up was placed before it got its size, so the first lookup after a start assumed the
  650 × 500 from `MainWindow.xaml`. With other `Popup` settings it could run off the screen.
- On a screen less than 1050 pixels high after scaling, such as a 1920 × 1080 laptop at 125%, a
  pop-up of the default size didn't always fit above the cursor. Its top, where the search box is,
  was cut off by up to 25 pixels.

## Decision

1. **The cursor's screen decides.** `PopupSizeLocationProvider.GetBounds` finds it with
   `MonitorFromPoint` and `GetMonitorInfo`. If Windows can't describe the screen, the primary one is
   used, with a warning in the log.

2. **Size and position are worked out together**, and `MainWindow` applies both on every lookup,
   before showing the pop-up. If the pop-up is already open, a lookup moves it to the cursor's
   screen and sizes it for that screen.

3. **The arithmetic is a separate function**, `Calculate`, which knows nothing about Windows, so the
   tests can cover any arrangement of screens. The rules are in
   `openspec/specs/popup-window/spec.md`.

4. **The top edge never goes above the screen.** Near the middle of a small screen, the pop-up sits
   up to 25 pixels closer to the cursor than the set distance. It can't cover the cursor, because its
   height is capped.

5. **The whole screen counts, including the taskbar's area**, as before.

6. **One conversion from pixels serves all screens.** Translator has no DPI entry in a manifest, so
   it runs as system DPI aware: Windows gives it one scale for all screens and stretches its windows
   on a screen with another scale.

## Alternatives rejected

- **`System.Windows.Forms.Screen`.** It would bring Windows Forms into the app for the sake of two
  Windows functions.
- **Avoiding the taskbar** (`rcWork` in place of `rcMonitor`). The agreed specs use the whole
  screen, and it would make the size caps smaller.
- **A lower height cap instead of the limit on the top edge.** It would make the pop-up smaller for
  every cursor position on a small screen, not just near the middle.
- **Making the app per-monitor DPI aware in the same change.** It would draw the pop-up sharply on a
  screen with different scaling, but it affects the whole app, including the tray icon library.

## Consequences

- On a screen whose scaling differs from the primary one's, the pop-up's text is slightly blurred,
  because Windows stretches it.
- When this was written, the change had not been tried on two real screens. Screens with different
  scaling are the least certain case: Microsoft's documentation says that Windows converts
  coordinates for such apps in "some APIs", without listing them.
- Each lookup logs the cursor, the screen and the pop-up's bounds, which is the place to look if a
  pop-up opens in the wrong place.

The original spec is in the history of the `popup-screen` branch (`SPEC-popup-screen.md`, from commit
`7141f34`).
