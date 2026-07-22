namespace SpearShield.App.Services;

/// <summary>
/// Manages application-wide state.
/// </summary>
public interface IApplicationStateService
{
    /// <summary>
    /// Gets the current application state.
    /// </summary>
    SpearShield.Core.Models.ApplicationState State { get; }

    /// <summary>
    /// Sets the current page.
    /// </summary>
    /// <param name="pageName">The page name (e.g., "Home", "Settings", "Recent").</param>
    void SetCurrentPage(string pageName);

    /// <summary>
    /// Sets the selected video.
    /// </summary>
    /// <param name="video">The selected video, or null to clear.</param>
    void SetSelectedVideo(SpearShield.Core.Models.SelectedVideo? video);

    /// <summary>
    /// Sets the busy state.
    /// </summary>
    /// <param name="isBusy">Whether the application is busy.</param>
    void SetBusy(bool isBusy);

    /// <summary>
    /// Sets the status message.
    /// </summary>
    /// <param name="message">The status message.</param>
    void SetStatusMessage(string message);

    /// <summary>
    /// Occurs when the application state changes.
    /// </summary>
    event EventHandler<string>? StateChanged;
}
