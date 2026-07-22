namespace SpearShield.App.Services;

/// <summary>
/// Manages application-level log messages.
/// </summary>
public interface ILogViewerService
{
    /// <summary>
    /// Gets the current log messages.
    /// </summary>
    IReadOnlyList<LogEntry> LogEntries { get; }

    /// <summary>
    /// Adds a log entry.
    /// </summary>
    /// <param name="entry">The log entry to add.</param>
    void AddLogEntry(LogEntry entry);

    /// <summary>
    /// Clears all log entries.
    /// </summary>
    void ClearLogs();

    /// <summary>
    /// Occurs when a new log entry is added.
    /// </summary>
    event EventHandler<LogEntry>? LogEntryAdded;
}

/// <summary>
/// Represents a single log entry.
/// </summary>
public sealed class LogEntry
{
    /// <summary>
    /// Gets or sets the timestamp.
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// Gets or sets the log level.
    /// </summary>
    public string Level { get; set; } = "Information";

    /// <summary>
    /// Gets or sets the log message.
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
