# Spec: open the pop-up on the screen the cursor is on

## Objective

The pop-up is placed and sized as if the primary screen were the only one. With the cursor on a
second screen to the right, it opens at the right edge of the primary screen instead. After this
change it opens next to the cursor on whichever screen the cursor is on, sized for that screen.

This is what `openspec/specs/popup-window/spec.md` already requires ("Placement at the cursor" and
"Size limits"). The code doesn't do it yet.

Two defects in the same calculation are fixed with it, because the new code replaces the lines that
cause them:

- **The first lookup after a start is placed with the wrong size.** The pop-up is placed first and
  sized second, so the first placement assumes the 650 × 500 from `MainWindow.xaml`. With
  `DefaultWidth` 800 and the cursor near the right edge, 150 pixels of it end up off the screen.
- **The pop-up can stick out above the screen.** On a screen less than 1050 pixels high after
  scaling, a pop-up of the default size doesn't always fit above the cursor. With the cursor near
  the middle, its top is cut off by up to 25 pixels, where the search box is. A 1920 × 1080 laptop
  at 125% scaling is 864 high, so it is affected.

**Acceptance criteria**

1. A lookup opens the pop-up on the screen the cursor is on, 25 pixels below the cursor by default.
2. Near the bottom or right edge of *that* screen it moves above the cursor or to the left, as it
   does now on the primary screen. It never spreads onto a neighbouring screen.
3. Its size is capped by that screen: half its width, and half its height after subtracting the
   distance from the cursor.
4. Screens to the left of the primary one or above it work too. Their coordinates are negative.
5. The first lookup after a start is placed the same way as every later one.
6. The pop-up's top edge is never above the top of the screen.
7. If the pop-up is already open and the cursor is on another screen, a lookup moves it there and
   sizes it for that screen.
8. With one screen, nothing changes except 5 and 6.
9. If Windows can't describe the screen, the primary screen is used, as now, with a warning in the
   log.

## Design

### The calculation

`PopupSizeLocationProvider` gets one method in place of `GetWidthAndHeight` and `GetLeftAndTop`.
It returns size and position together, so one can't be used without the other:

```csharp
public Rect GetBounds(Window window)
```

It finds the cursor and the screen, then calls a separate function that does only arithmetic:

```csharp
public static Rect Calculate(Point cursor, Rect screen, PopupSettings settings)
```

| Value | Rule |
|---|---|
| Width | the smaller of `DefaultWidth` and half the screen's width |
| Height | the smaller of `DefaultHeight` and half of (the screen's height − `VerticalOffsetFromCursor`) |
| Left | the cursor, or the screen's right edge − width if it would run past that edge |
| Top | the cursor + offset. If the pop-up would run past the bottom edge: the cursor − offset − height, but not above the screen's top edge |

These are today's rules, with the screen's own edges in place of 0 and the primary screen's size.
The limit on the top edge is new. It can't push the pop-up over the cursor: whenever the pop-up
flips above it, the cursor is at least one pop-up height below the top of the screen.

### Finding the screen

`GetCursorPos`, then `MonitorFromPoint` with `MONITOR_DEFAULTTONEAREST`, then `GetMonitorInfo`.
Its `rcMonitor` is the whole screen. The cursor and the screen are both converted with the
window's `TransformFromDevice`, as the cursor is now.

### The window

In `MainWindow.OnNavigationRequested`, a lookup sets `Width`, `Height`, `Left` and `Top` from
`GetBounds` before `ShowWindow()`, which no longer sets the size. Searches from inside the pop-up
still leave it where it is.

### Scaling

Translator has no manifest entry for DPI, and a WPF probe on .NET 10 confirmed that it therefore
runs as *system DPI aware*. Windows gives such a program one scale for all screens and stretches
its windows on a screen with another scale. So one conversion is right for every screen, and the
pop-up keeps its apparent size.

Microsoft's documentation says that Windows converts "some APIs" this way, without listing them.
Screens with different scaling are therefore the one case that must be seen working by hand.

## Files

- `Translator/PopupSizeLocationProvider.cs`
- `Translator/MainWindow.xaml.cs` (`OnNavigationRequested`, `ShowWindow`)
- `Translator.Tests/PopupSizeLocationProviderTests.cs` (new)
- `openspec/specs/popup-window/spec.md`: the limit on the top edge, with a scenario, in "Placement
  at the cursor"
- `openspec/extraction.md`: the rules are no longer ahead of the code, unless the file has been
  deleted by then

`README.md` doesn't change: it already says "next to the cursor".

## Testing

- **Automated (xUnit)**, on `Calculate`:

  | Screen | Cursor | Settings | Pop-up: left, top, width, height |
  |---|---|---|---|
  | 1920 × 1080 at 0, 0 | 600, 300 | default | 600, 325, 650, 500 |
  | the same | 600, 700 | default | 600, 175, 650, 500 |
  | the same | 1500, 300 | default | 1270, 325, 650, 500 |
  | 1920 × 1080 at 1920, 0 | 2500, 300 | default | 2500, 325, 650, 500 |
  | 1920 × 1080 at −1920, −200 | −1000, 100 | default | −1000, 125, 650, 500 |
  | 1280 × 720 at 0, 0 | 600, 300 | default | 600, 325, 640, 347.5 |
  | the same | 640, 360 | default | 640, 0, 640, 347.5 (was −12.5 from the top) |

- **By hand, one screen (1920 × 1080 at 100%)**:
  - [ ] Set `"Popup": { "DefaultWidth": 800, "DefaultHeight": 800 }` and restart. The first lookup,
        with the cursor near the right edge, shows the whole pop-up (5)
  - [ ] With the same settings, a lookup with the cursor at mid-height shows the whole search
        box (6)
  - [ ] With the default settings, lookups in the middle and near the bottom and right edges look
        the same as before (8)
- **By hand, two screens**:
  - [ ] A lookup on each screen opens the pop-up there, in the middle and near the bottom and right
        edges (1, 2)
  - [ ] The same with the second screen to the left of the primary one (4)
  - [ ] The same with the two screens at different scaling, such as 100% and 150% (see "Scaling")
  - [ ] With the pop-up open, move the cursor to the other screen without clicking and press
        Ctrl+Space: the pop-up moves there (7)

The PC this was written on had one screen connected. The second list needs another one.

## Boundaries

- Branch `popup-screen`, from `dotnet-10`, because the specs it refers to aren't in `main` yet. Its
  PR follows that one. Push only after the by-hand check.
- **Out of scope:** drawing the pop-up sharply on a screen with different scaling. Windows
  stretches it there, so its text is slightly blurred. Fixing that means making the whole app
  per-monitor DPI aware, including the tray icon library.
- **Rejected:** `System.Windows.Forms.Screen`. It would bring Windows Forms into the app for the
  sake of two Windows functions.

## Open questions

1. **Should the pop-up avoid the taskbar?** The rules use the whole screen, as now, so the last 48
   or so pixels of the pop-up can end up in the taskbar's area. Using `rcWork` in place of
   `rcMonitor` would avoid that, and would make the size caps slightly smaller. *Suggested: no. Keep
   the whole screen, which is what the agreed specs say.*
2. **Is the limit on the top edge right?** With the cursor near the middle of a small screen, the
   pop-up would sit up to 25 pixels closer to the cursor than the set distance. *Suggested: yes. The
   alternative is a slightly lower height cap, which would change "Size limits".*
