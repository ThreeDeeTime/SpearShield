using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.Core.Models;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the main application shell.
/// </summary>
public sealed class MainWindowViewModel : ViewModelBase
{
    private readonly IApplicationStateService _stateService;
    private readonly ILogViewerService _logViewerService;
    private readonly ILogger<MainWindowViewModel> _logger;
    private string _currentPage = "Home";
    private string _statusMessage = "Ready";
    private bool _isBusy;

    /// <summary>
    /// Initializes a new instance of the <see cref="MainWindowViewModel"/> class.
    /// </summary>
    /// <param name="stateService">The application state service.</param>
    /// <param name="logViewerService">The log viewer service.</param>
    /// <param name="logger">The logger.</param>
    public MainWindowViewModel(
        IApplicationStateService stateService,
        ILogViewerService logViewerService,
        ILogger<MainWindowViewModel> logger)
    {
        _stateService = stateService ?? throw new ArgumentNullException(nameof(stateService));
        _logViewerService = logViewerService ?? throw new ArgumentNullException(nameof(logViewerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _stateService.StateChanged += (_, changedProperty) =>
        {
            HandleStateChange(changedProperty);
        };

        _logger.LogInformation("MainWindowViewModel initialized");
    }

    /// <summary>
    /// Gets or sets the current page.
    /// </summary>
    public string CurrentPage
    {
        get => _currentPage;
        set
        {
            if (SetProperty(ref _currentPage, value))
            {
                _stateService.SetCurrentPage(value);
            }
        }
    }

    /// <summary>
    /// Gets or sets the status message.
    /// </summary>
    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    /// Gets or sets whether the application is busy.
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
            {
                _stateService.SetBusy(value);
            }
        }
    }

    /// <summary>
    /// Navigates to the specified page.
    /// </summary>
    /// <param name="pageName">The page name.</param>
    public void NavigateToPage(string pageName)
    {
        CurrentPage = pageName;
        _logger.LogInformation($"Navigated to {pageName}");
    }

    private void HandleStateChange(string changedProperty)
    {
        switch (changedProperty)
        {
            case "StatusMessage":
                StatusMessage = _stateService.State.StatusMessage;
                break;
            case "IsBusy":
                IsBusy = _stateService.State.IsBusy;
                break;
        }
    }
}
