using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the Log Viewer.
/// </summary>
public sealed class LogViewerViewModel : ViewModelBase
{
    private readonly ILogViewerService _logViewerService;
    private readonly ILogger<LogViewerViewModel> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="LogViewerViewModel"/> class.
    /// </summary>
    /// <param name="logViewerService">The log viewer service.</param>
    /// <param name="logger">The logger.</param>
    public LogViewerViewModel(
        ILogViewerService logViewerService,
        ILogger<LogViewerViewModel> logger)
    {
        _logViewerService = logViewerService ?? throw new ArgumentNullException(nameof(logViewerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInformation("LogViewerViewModel initialized");
    }

    /// <summary>
    /// Gets the log entries.
    /// </summary>
    public IReadOnlyList<LogEntry> LogEntries => _logViewerService.LogEntries;

    /// <summary>
    /// Clears all log entries.
    /// </summary>
    public void ClearLogs()
    {
        _logViewerService.ClearLogs();
        _logger.LogInformation("Logs cleared");
    }
}
