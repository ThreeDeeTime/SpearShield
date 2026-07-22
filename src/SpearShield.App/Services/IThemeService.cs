namespace SpearShield.App.Services;

/// <summary>
/// Default implementation of <see cref="IThemeService"/>.
/// </summary>
public sealed class ThemeService : IThemeService
{
    private const string DefaultTheme = "Dark";
    private static readonly string[] SupportedThemesArray = { "Dark" };

    private string _currentTheme = DefaultTheme;

    /// <summary>
    /// Gets the current theme.
    /// </summary>
    public string CurrentTheme => _currentTheme;

    /// <summary>
    /// Gets supported themes.
    /// </summary>
    public IReadOnlyList<string> SupportedThemes => SupportedThemesArray.AsReadOnly();

    /// <summary>
    /// Occurs when the theme changes.
    /// </summary>
    public event EventHandler<string>? ThemeChanged;

    /// <summary>
    /// Sets the application theme.
    /// </summary>
    /// <param name="theme">The theme name.</param>
    public void SetTheme(string theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
        {
            throw new ArgumentException("Theme name cannot be empty.", nameof(theme));
        }

        if (!SupportedThemes.Contains(theme))
        {
            throw new InvalidOperationException($"Unsupported theme: {theme}");
        }

        _currentTheme = theme;
        ThemeChanged?.Invoke(this, theme);
    }
}
