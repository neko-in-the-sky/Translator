using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using Hardcodet.Wpf.TaskbarNotification.Interop;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Web.WebView2.Core;
using Translator.Blocklist;
using Translator.Configuration;
using Translator.Logging;

namespace Translator;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _mainWindowViewModel;
    private readonly BlocklistManager _blocklistManager;
    private readonly PageFilterScript _pageFilterScript;
    private readonly PageFilterReports _pageFilterReports;
    private readonly ILogger<MainWindow> _logger;
    private readonly PopupSizeLocationProvider _popupSizeLocationProvider;
    private readonly IConfiguration _configuration;

    // Completed once the page filter is registered, or has failed to be, so that no navigation
    // starts before it applies.
    private readonly TaskCompletionSource _pageFilterRegistered = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public MainWindow(MainWindowViewModel mainWindowViewModel, PopupSizeLocationProvider popupSizeLocationProvider,
        BlocklistManager blocklistManager, PageFilterScript pageFilterScript, PageFilterReports pageFilterReports,
        IConfiguration configuration,
        ILogger<MainWindow> logger)
    {
        _mainWindowViewModel = mainWindowViewModel;
        _popupSizeLocationProvider = popupSizeLocationProvider;
        _blocklistManager = blocklistManager;
        _pageFilterScript = pageFilterScript;
        _pageFilterReports = pageFilterReports;
        _configuration = configuration;
        _logger = logger;

        _mainWindowViewModel.NavigationRequested += OnNavigationRequested;

        // The tray icon library computes its DPI factor lazily, on first use, by creating a window, which pumps
        // messages. If that first use is a tray click, the next click message reads the factor mid-computation and
        // the menu opens in the wrong place. Computing it here, before InitializeComponent creates the tray icon,
        // keeps it out of the message handler.
        _ = SystemInfo.DpiFactorX;

        InitializeComponent();
        InitializeWebView2();

        // Stored in the window's own resources, which take precedence over Popup.xaml's fallback.
        var accentColor = AccentColor.TryGet();
        if (accentColor != null)
        {
            Resources["AccentBrush"] = new SolidColorBrush(accentColor.Value);
        }
        else
        {
            _logger.LogWarning("Unable to read the Windows accent colour; using the default blue");
        }

        DataContext = _mainWindowViewModel;

        SourceInitialized += (_, _) =>
        {
            if (WindowCorners.TryRound(this))
            {
                WindowBorder.BorderThickness = new Thickness(0);
            }
        };

        Top = 100000;
        Left = 100000;
        Loaded += (_, _) =>
        {
            HideWindow();
            _mainWindowViewModel.Init(this);
            Top = 0;
            Left = 0;
        };
    }

    private void OnNavigationRequested(NavigationRequestedEventArgs args)
    {
        Application.Current.Dispatcher.BeginInvoke(() =>
        {
            if (args.IsFromHotkey)
            {
                var bounds = _popupSizeLocationProvider.GetBounds(this);
                (Width, Height) = (bounds.Width, bounds.Height);
                (Left, Top) = (bounds.Left, bounds.Top);
            }

            ShowWindow();
            if (!string.IsNullOrEmpty(args.Url))
            {
                NavigateToBlankPage();
                NavigateToUrl(args.Url);
            }
            else if (!string.IsNullOrEmpty(args.Page))
            {
                NavigateToPage(args.Page);
            }
        });
    }

    private void InitializeWebView2()
    {
        WebBrowser.CoreWebView2InitializationCompleted += async (_, initializationCompletedArgs) =>
        {
            if (!initializationCompletedArgs.IsSuccess)
            {
                _logger.LogError("CoreWebView2 initialization failed.");
                _pageFilterRegistered.TrySetResult();
                return;
            }

            WebBrowser.CoreWebView2.AddWebResourceRequestedFilter("*", CoreWebView2WebResourceContext.All);
            WebBrowser.CoreWebView2.WebResourceRequested += (_, webResourceRequestedArgs) =>
            {
                var requestUrl = webResourceRequestedArgs.Request.Uri;
                _logger.LogInformation("Requested {Url}", requestUrl);
                var blockResponse = _blocklistManager.TryBlock(requestUrl);
                if (blockResponse != null)
                {
                    _logger.LogInformation("Blocked");
                    webResourceRequestedArgs.Response = WebBrowser.CoreWebView2.Environment
                        .CreateWebResourceResponse(null, blockResponse.StatusCode, blockResponse.Reason, "");
                }
            };

            WebBrowser.CoreWebView2.WebMessageReceived += (_, webMessageReceivedArgs) =>
            {
                _pageFilterReports.Handle(webMessageReceivedArgs.WebMessageAsJson, webMessageReceivedArgs.Source);
            };

            try
            {
                await WebBrowser.CoreWebView2.AddScriptToExecuteOnDocumentCreatedAsync(_pageFilterScript.Text);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to register the page filter; pages will show unfiltered");
            }
            finally
            {
                _pageFilterRegistered.TrySetResult();
            }
        };
    }

    private void ShowWindow()
    {
        if (!IsVisible)
        {
            Show();
        }

        Activate();
        Topmost = true;
        Topmost = false;
        QueryTextBox.Focus();
    }

    private void HideWindow()
    {
        if (IsVisible)
        {
            NavigateToBlankPage();
            Hide();
        }
    }

    private void NavigateToBlankPage()
    {
        NavigateToUrl("about:blank");
    }

    private void NavigateToUrl(string url)
    {
        Application.Current.Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                await WebBrowser.EnsureCoreWebView2Async();
                await _pageFilterRegistered.Task;
                WebBrowser.CoreWebView2.Settings.IsScriptEnabled = true;
                _logger.LogInformation("Navigating to {Url}", url);
                WebBrowser.CoreWebView2.Navigate(url);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to navigate to the URL {Url}", url);
            }
        });
    }

    private void NavigateToPage(string page)
    {
        Application.Current.Dispatcher.BeginInvoke(async () =>
        {
            try
            {
                await WebBrowser.EnsureCoreWebView2Async();
                WebBrowser.NavigateToString(page);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Failed to navigate to a page.");
            }
        });
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            HideWindow();
        }
    }

    private void Window_Deactivated(object sender, EventArgs e)
    {
        HideWindow();
    }

    private void MenuItemExit_Click(object sender, RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    private void MenuItemTranslate_Click(object sender, RoutedEventArgs e)
    {
        _mainWindowViewModel.TranslateFromClipboard(fromHotKey: false);
    }

    private void MenuItemOpenFolder_Click(object sender, RoutedEventArgs e)
    {
        string directoryPath = AppContext.BaseDirectory;
        if (!string.IsNullOrEmpty(directoryPath))
        {
            Process.Start("explorer.exe", directoryPath);
        }
        else
        {
            _logger.LogWarning("Unable to locate the directory of the current application.");
        }
    }

    private void MenuItemOpenSettingsFolder_Click(object sender, RoutedEventArgs e)
    {
        var directoryPath = Path.GetDirectoryName(UserSettingsFile.DefaultPath)!;
        try
        {
            // The folder is normally created at startup, but the user may have deleted it since.
            Directory.CreateDirectory(directoryPath);
            Process.Start("explorer.exe", directoryPath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(exception, "Unable to open the settings folder {Path}", directoryPath);
        }
    }

    private void MenuItemOpenLogsFolder_Click(object sender, RoutedEventArgs e)
    {
        var directoryPath = LogFolder.Find(_configuration);
        if (directoryPath == null)
        {
            _logger.LogWarning("Unable to open the logs folder: no File sink with a path is configured");
            return;
        }

        try
        {
            // Serilog creates the folder when it opens a log file, but it may not have done so yet.
            Directory.CreateDirectory(directoryPath);
            Process.Start("explorer.exe", directoryPath);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(exception, "Unable to open the logs folder {Path}", directoryPath);
        }
    }

    private void QueryTextBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            _mainWindowViewModel.CurrentSearchCommand.Command.Execute(null);
        }
    }
}