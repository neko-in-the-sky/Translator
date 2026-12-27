using System.Windows;
using Translator.Configuration;

namespace Translator.Tests;

public class PopupSizeLocationProviderTests
{
    private static readonly Rect FullHd = new(0, 0, 1920, 1080);
    private static readonly Rect SmallScreen = new(0, 0, 1280, 720);

    private static PopupSettings Settings(int width = 650, int height = 500) =>
        new() { DefaultWidth = width, DefaultHeight = height, VerticalOffsetFromCursor = 25 };

    [Theory]
    [InlineData(600, 300, 600, 325)]
    [InlineData(600, 555, 600, 580)]        // ends exactly at the bottom edge
    [InlineData(600, 700, 600, 175)]        // no room below: above the cursor
    [InlineData(1270, 300, 1270, 325)]      // ends exactly at the right edge
    [InlineData(1500, 300, 1270, 325)]      // no room on the right: moved left
    [InlineData(1500, 700, 1270, 175)]
    public void Calculate_PrimaryScreen_StaysNextToTheCursor(double x, double y, double left, double top)
    {
        Assert.Equal(new Rect(left, top, 650, 500),
            PopupSizeLocationProvider.Calculate(new Point(x, y), FullHd, Settings()));
    }

    [Theory]
    [InlineData(1920, 0, 2500, 300, 2500, 325)]
    [InlineData(1920, 0, 3500, 300, 3190, 325)]             // its right edge, not the primary one's
    [InlineData(1920, 0, 2500, 700, 2500, 175)]
    [InlineData(-1920, -200, -1000, 100, -1000, 125)]       // left of the primary screen and higher
    [InlineData(-1920, -200, -300, 100, -650, 125)]         // doesn't spread onto the primary screen
    [InlineData(-1920, -200, -1000, 500, -1000, -25)]       // above the cursor, still on its own screen
    [InlineData(0, 1080, 600, 1700, 600, 1175)]             // below the primary screen
    public void Calculate_OtherScreen_StaysOnThatScreen(double screenLeft, double screenTop,
        double x, double y, double left, double top)
    {
        var screen = new Rect(screenLeft, screenTop, 1920, 1080);

        var bounds = PopupSizeLocationProvider.Calculate(new Point(x, y), screen, Settings());

        Assert.Equal(new Rect(left, top, 650, 500), bounds);
        Assert.True(screen.Contains(bounds));
    }

    [Fact]
    public void Calculate_SmallScreen_CapsTheSize()
    {
        Assert.Equal(new Rect(600, 325, 640, 347.5),
            PopupSizeLocationProvider.Calculate(new Point(600, 300), SmallScreen, Settings()));
    }

    [Fact]
    public void Calculate_LargerThanHalfTheScreen_CapsTheSize()
    {
        Assert.Equal(new Rect(100, 125, 960, 527.5),
            PopupSizeLocationProvider.Calculate(new Point(100, 100), FullHd, Settings(5000, 5000)));
    }

    [Fact]
    public void Calculate_NoRoomAboveTheCursor_StartsAtTheTopOfTheScreen()
    {
        Assert.Equal(new Rect(640, 0, 640, 347.5),
            PopupSizeLocationProvider.Calculate(new Point(640, 360), SmallScreen, Settings()));
    }

    /// <summary>
    /// Wherever the cursor is, the whole pop-up is on the screen and doesn't cover the cursor.
    /// </summary>
    [Theory]
    [InlineData(0, 0, 1920, 1080)]
    [InlineData(0, 0, 1536, 864)]           // 1920 x 1080 at 125% scaling
    [InlineData(0, 0, 1280, 720)]
    [InlineData(-1280, -300, 1280, 720)]
    public void Calculate_AnyCursorPosition_FitsTheScreenAndLeavesTheCursorFree(double screenLeft, double screenTop,
        double screenWidth, double screenHeight)
    {
        var screen = new Rect(screenLeft, screenTop, screenWidth, screenHeight);
        for (var x = screen.Left; x < screen.Right; x += 40)
        {
            for (var y = screen.Top; y < screen.Bottom; y++)
            {
                var bounds = PopupSizeLocationProvider.Calculate(new Point(x, y), screen, Settings());

                Assert.True(screen.Contains(bounds), $"cursor at {x}, {y}: {bounds} is not on the screen");
                Assert.True(y < bounds.Top || y >= bounds.Bottom, $"cursor at {x}, {y}: {bounds} covers it");
            }
        }
    }
}
