namespace SpearShield.Core.Models;

/// <summary>
/// Represents the current application state.
/// </summary>
public sealed class ApplicationState
{
    /// <summary>
    /// Gets or sets the current page being displayed.
    /// </summary>
    public string CurrentPage { get; set; } = "Home";

    /// <summary>
    /// Gets or sets the selected video file.
    /// </summary>
    public SelectedVideo? SelectedVideo { get; set; }

    /// <summary>
    /// Gets or sets whether the application is busy processing.
    /// </summary>
    public bool IsBusy { get; set; }

    /// <summary>
    /// Gets or sets the current processing status message.
    /// </summary>
    public string StatusMessage { get; set; } = "Ready";

    /// <summary>
    /// Gets or sets the current project (future use).
    /// </summary>
    public string? CurrentProject { get; set; }
}
