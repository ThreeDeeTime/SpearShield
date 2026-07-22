namespace SpearShield.App.Services;

/// <summary>
/// Default implementation of <see cref="ILogViewerService"/>.
/// </summary>
public sealed class LogViewerService : ILogViewerService
{
    private readonly List<LogEntry> _logEntries = new();
    private readonly object _lockObject = new();

    /// <summary>
    /// Gets the current log messages.
    /// </summary>
    public IReadOnlyList<LogEntry> LogEntries
    {
        get
        {
            lock (_lockObject)
            {
                return _logEntries.AsReadOnly();
            }
        }
    }

    /// <summary>
    /// Occurs when a new log entry is added.
    /// </summary>
    public event EventHandler<LogEntry>? LogEntryAdded;

    /// <summary>
    /// Adds a log entry.
    /// </summary>
    /// <param name="entry">The log entry to add.</param>
    public void AddLogEntry(LogEntry entry)
    {
        if (entry == null)
        {
            throw new ArgumentNullException(nameof(entry));
        }

        lock (_lockObject)
        {
            _logEntries.Add(entry);
        }

        LogEntryAdded?.Invoke(this, entry);
    }

    /// <summary>
    /// Clears all log entries.
    /// </summary>
    public void ClearLogs()
    {
        lock (_lockObject)
        {
            _logEntries.Clear();
        }
    }
}
