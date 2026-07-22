using System.ComponentModel;
using Microsoft.Extensions.Logging;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the Navigation Sidebar.
/// </summary>
public sealed class NavigationSidebarViewModel : ViewModelBase
{
    private readonly ILogger<NavigationSidebarViewModel> _logger;
    private string _selectedPage = "Home";

    /// <summary>
    /// Occurs when the user navigates to a page.
    /// </summary>
    public event EventHandler<string>? PageSelected;

    /// <summary>
    /// Initializes a new instance of the <see cref="NavigationSidebarViewModel"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public NavigationSidebarViewModel(ILogger<NavigationSidebarViewModel> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _logger.LogInformation("NavigationSidebarViewModel initialized");
    }

    /// <summary>
    /// Gets or sets the selected page.
    /// </summary>
    public string SelectedPage
    {
        get => _selectedPage;
        set
        {
            if (SetProperty(ref _selectedPage, value))
            {
                PageSelected?.Invoke(this, value);
            }
        }
    }
}
