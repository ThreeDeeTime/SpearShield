namespace SpearShield.Core.Models;

/// <summary>
/// Represents a selected video file with metadata.
/// </summary>
public sealed class SelectedVideo
{
    /// <summary>
    /// Gets the full file path.
    /// </summary>
    public required string FilePath { get; init; }

    /// <summary>
    /// Gets the filename only.
    /// </summary>
    public string FileName => Path.GetFileName(FilePath);

    /// <summary>
    /// Gets the file size in bytes.
    /// </summary>
    public long FileSize { get; init; }

    /// <summary>
    /// Gets the selection timestamp.
    /// </summary>
    public DateTime SelectedAt { get; init; }
}
