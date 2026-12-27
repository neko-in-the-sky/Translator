using System;
using System.Runtime.InteropServices;
using System.Windows;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Translator.Configuration;

namespace Translator;

/// <summary>
/// Determines the location and the size of the pop-up.
/// </summary>
public class PopupSizeLocationProvider(
    ILogger<PopupSizeLocationProvider> logger,
    IOptions<ApplicationSettings> applicationSettings)
{
    /// <summary>
    /// Makes <see cref="MonitorFromPoint"/> return the nearest screen if the point is on none.
    /// </summary>
    private const uint MonitorDefaultToNearest = 2;

    private readonly PopupSettings _popupSettings = applicationSettings.Value.UserSettings.Popup;

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out PointUser32 lpPoint);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromPoint(PointUser32 pt, uint dwFlags);

    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")]
    private static extern bool GetMonitorInfo(IntPtr hMonitor, ref MonitorInfo lpmi);

    /// <summary>
    /// Returns where a lookup opens the pop-up: next to the cursor, on the screen the cursor is on.
    /// </summary>
    /// <param name="window">The pop-up, which must have been shown before.</param>
    public Rect GetBounds(Window window)
    {
        GetCursorPos(out var cursorPixels);

        // Translator is system DPI aware: Windows gives it one scale for all screens, so the same
        // conversion is right for each of them.
        var pixelsToDip = PresentationSource.FromVisual(window).CompositionTarget.TransformFromDevice;
        var cursor = pixelsToDip.Transform(new Point(cursorPixels.X, cursorPixels.Y));

        Rect screen;
        var monitorInfo = new MonitorInfo { Size = Marshal.SizeOf<MonitorInfo>() };
        if (GetMonitorInfo(MonitorFromPoint(cursorPixels, MonitorDefaultToNearest), ref monitorInfo))
        {
            var pixels = monitorInfo.Monitor;
            screen = new Rect(
                pixelsToDip.Transform(new Point(pixels.Left, pixels.Top)),
                pixelsToDip.Transform(new Point(pixels.Right, pixels.Bottom)));
        }
        else
        {
            logger.LogWarning("Unable to find the screen the cursor is on; using the primary screen");
            screen = new Rect(0, 0, SystemParameters.PrimaryScreenWidth, SystemParameters.PrimaryScreenHeight);
        }

        var bounds = Calculate(cursor, screen, _popupSettings);
        logger.LogInformation("The cursor is at {Cursor} on the screen {Screen}; the pop-up opens at {Bounds}",
            cursor, screen, bounds);
        return bounds;
    }

    /// <summary>
    /// Fits the pop-up next to the cursor. All values are in the same units and the same coordinate space.
    /// </summary>
    public static Rect Calculate(Point cursor, Rect screen, PopupSettings settings)
    {
        var offset = settings.VerticalOffsetFromCursor;
        var width = Math.Min(settings.DefaultWidth, screen.Width / 2);
        var height = Math.Min(settings.DefaultHeight, (screen.Height - offset) / 2);

        var left = Math.Min(cursor.X, screen.Right - width);
        var top = cursor.Y + offset;
        if (top + height > screen.Bottom)
        {
            // With the cursor near the middle of a small screen, there isn't quite enough room above it
            // either. Moving down to the top edge can't cover the cursor, because the height is capped.
            top = Math.Max(cursor.Y - offset - height, screen.Top);
        }

        return new Rect(left, top, width, height);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct PointUser32
    {
        public int X;
        public int Y;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RectUser32
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    /// <summary>
    /// See https://learn.microsoft.com/en-us/windows/win32/api/winuser/ns-winuser-monitorinfo.
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct MonitorInfo
    {
        public int Size;
        public RectUser32 Monitor;
        public RectUser32 WorkArea;
        public uint Flags;
    }
}
