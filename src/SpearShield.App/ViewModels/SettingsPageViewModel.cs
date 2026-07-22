using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the Settings page.
/// </summary>
public sealed class SettingsPageViewModel : ViewModelBase
{
    private readonly IThemeService _themeService;
    private readonly ILogger<SettingsPageViewModel> _logger;
    private string _replacementName = "Iron_Spear";
    private bool _darkThemeEnabled = true;

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsPageViewModel"/> class.
    /// </summary>
    /// <param name="themeService">The theme service.</param>
    /// <param name="logger">The logger.</param>
    public SettingsPageViewModel(
        IThemeService themeService,
        ILogger<SettingsPageViewModel> logger)
    {
        _themeService = themeService ?? throw new ArgumentNullException(nameof(themeService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _logger.LogInformation("SettingsPageViewModel initialized");
    }

    /// <summary>
    /// Gets or sets the default replacement name.
    /// </summary>
    public string ReplacementName
    {
        get => _replacementName;
        set => SetProperty(ref _replacementName, value);
    }

    /// <summary>
    /// Gets or sets whether the dark theme is enabled.
    /// </summary>
    public bool DarkThemeEnabled
    {
        get => _darkThemeEnabled;
        set
        {
            if (SetProperty(ref _darkThemeEnabled, value) && value)
            {
                _themeService.SetTheme("Dark");
                _logger.LogInformation("Theme changed to Dark");
            }
        }
    }
}
