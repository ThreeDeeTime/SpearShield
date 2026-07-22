using SpearShield.Core.Models;

namespace SpearShield.App.Services;

/// <summary>
/// Default implementation of <see cref="IApplicationStateService"/>.
/// </summary>
public sealed class ApplicationStateService : IApplicationStateService
{
    private readonly ApplicationState _state = new();
    private readonly object _lockObject = new();

    /// <summary>
    /// Gets the current application state.
    /// </summary>
    public ApplicationState State
    {
        get
        {
            lock (_lockObject)
            {
                return _state;
            }
        }
    }

    /// <summary>
    /// Occurs when the application state changes.
    /// </summary>
    public event EventHandler<string>? StateChanged;

    /// <summary>
    /// Sets the current page.
    /// </summary>
    /// <param name="pageName">The page name.</param>
    public void SetCurrentPage(string pageName)
    {
        if (string.IsNullOrWhiteSpace(pageName))
        {
            throw new ArgumentException("Page name cannot be empty.", nameof(pageName));
        }

        lock (_lockObject)
        {
            _state.CurrentPage = pageName;
        }

        StateChanged?.Invoke(this, "CurrentPage");
    }

    /// <summary>
    /// Sets the selected video.
    /// </summary>
    /// <param name="video">The selected video, or null to clear.</param>
    public void SetSelectedVideo(SelectedVideo? video)
    {
        lock (_lockObject)
        {
            _state.SelectedVideo = video;
        }

        StateChanged?.Invoke(this, "SelectedVideo");
    }

    /// <summary>
    /// Sets the busy state.
    /// </summary>
    /// <param name="isBusy">Whether the application is busy.</param>
    public void SetBusy(bool isBusy)
    {
        lock (_lockObject)
        {
            _state.IsBusy = isBusy;
        }

        StateChanged?.Invoke(this, "IsBusy");
    }

    /// <summary>
    /// Sets the status message.
    /// </summary>
    /// <param name="message">The status message.</param>
    public void SetStatusMessage(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
        {
            throw new ArgumentException("Status message cannot be empty.", nameof(message));
        }

        lock (_lockObject)
        {
            _state.StatusMessage = message;
        }

        StateChanged?.Invoke(this, "StatusMessage");
    }
}
