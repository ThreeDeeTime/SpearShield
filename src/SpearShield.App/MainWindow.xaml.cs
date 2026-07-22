using Avalonia.Controls;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.App.ViewModels;
using SpearShield.App.Views;
using SpearShield.App.Views.Pages;

namespace SpearShield.App;

/// <summary>
/// Main window for the SpearShield application.
/// </summary>
public partial class MainWindow : Window
{
    private readonly IApplicationStateService _stateService;
    private readonly ILogViewerService _logViewerService;
    private readonly ILogger<MainWindow> _logger;
    private readonly MainWindowViewModel _viewModel;
    private ListBox? _logListBox;
    private TextBlock? _logCountBlock;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindow"/> class.
    /// </summary>
    /// <param name="stateService">The application state service.</param>
    /// <param name="logViewerService">The log viewer service.</param>
    /// <param name="logger">The logger.</param>
    /// <param name="viewModel">The main window view model.</param>
    public MainWindow(
        IApplicationStateService stateService,
        ILogViewerService logViewerService,
        ILogger<MainWindow> logger,
        MainWindowViewModel viewModel)
    {
        _stateService = stateService ?? throw new ArgumentNullException(nameof(stateService));
        _logViewerService = logViewerService ?? throw new ArgumentNullException(nameof(logViewerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));

        InitializeComponent();
        DataContext = _viewModel;
        SetupInitialPage();
        SubscribeToLogEvents();
        _logger.LogInformation("Main window initialized");
    }

    private void SetupInitialPage()
    {
        var pageContainer = this.FindControl<ContentControl>("PageContainer");
        if (pageContainer != null)
        {
            pageContainer.Content = new HomePage();
        }
    }

    private void OnNavigationButtonClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (sender is Button button)
        {
            var pageName = button.Name switch
            {
                "HomeButton" => "Home",
                "RecentButton" => "Recent",
                "SettingsButton" => "Settings",
                _ => "Home"
            };

            var pageContainer = this.FindControl<ContentControl>("PageContainer");
            if (pageContainer != null)
            {
                pageContainer.Content = pageName switch
                {
                    "Home" => new HomePage(),
                    "Recent" => new RecentProjectsPage(),
                    "Settings" => new SettingsPage(),
                    _ => new HomePage()
                };
            }

            _viewModel.NavigateToPage(pageName);
        }
    }

    private void OnClearLogsClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _logViewerService.ClearLogs();
        _logListBox?.Items?.Clear();
        UpdateLogCount();
    }

    private void SubscribeToLogEvents()
    {
        _logListBox = this.FindControl<ListBox>("LogListBox");
        _logCountBlock = this.FindControl<TextBlock>("LogCountBlock");

        _logViewerService.LogEntryAdded += (_, entry) =>
        {
            if (_logListBox?.Items != null)
            {
                var logText = $"[{entry.Timestamp:HH:mm:ss}] {entry.Level}: {entry.Message}";
                _logListBox.Items.Add(logText);
                if (_logListBox.Items.Count > 0)
                {
                    _logListBox.SelectedIndex = _logListBox.Items.Count - 1;
                }
                UpdateLogCount();
            }
        };
    }

    private void UpdateLogCount()
    {
        if (_logCountBlock != null)
        {
            _logCountBlock.Text = $"Log entries: {_logListBox?.Items?.Count ?? 0}";
        }
    }
}
