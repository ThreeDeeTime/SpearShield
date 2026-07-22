using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the Recent Projects page.
/// </summary>
public sealed class RecentProjectsPageViewModel : ViewModelBase
{
    private readonly ILogger<RecentProjectsPageViewModel> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecentProjectsPageViewModel"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public RecentProjectsPageViewModel(ILogger<RecentProjectsPageViewModel> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInformation("RecentProjectsPageViewModel initialized");
    }
}
