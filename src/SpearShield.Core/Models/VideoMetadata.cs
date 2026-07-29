namespace SpearShield.Core.Models;

/// <summary>
/// Represents metadata for a video file.
/// </summary>
public sealed class VideoMetadata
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
    /// Gets the video file size in bytes.
    /// </summary>
    public long FileSize { get; init; }

    /// <summary>
    /// Gets the video duration.
    /// </summary>
    public TimeSpan Duration { get; init; }

    /// <summary>
    /// Gets the video width in pixels.
    /// </summary>
    public int Width { get; init; }

    /// <summary>
    /// Gets the video height in pixels.
    /// </summary>
    public int Height { get; init; }

    /// <summary>
    /// Gets the video resolution (e.g., "1920x1080").
    /// </summary>
    public string Resolution => $"{Width}x{Height}";

    /// <summary>
    /// Gets the frames per second.
    /// </summary>
    public double FramesPerSecond { get; init; }

    /// <summary>
    /// Gets the estimated total frame count.
    /// </summary>
    public long EstimatedFrameCount => (long)(Duration.TotalSeconds * FramesPerSecond);

    /// <summary>
    /// Gets the video codec name (e.g., "h264", "hevc").
    /// </summary>
    public required string VideoCodec { get; init; }

    /// <summary>
    /// Gets the bitrate in bits per second.
    /// </summary>
    public long? Bitrate { get; init; }

    /// <summary>
    /// Gets the number of video streams.
    /// </summary>
    public int VideoStreamCount { get; init; }

    /// <summary>
    /// Gets the number of audio streams.
    /// </summary>
    public int AudioStreamCount { get; init; }

    /// <summary>
    /// Gets the formatted file size string (e.g., "1.5 GB").
    /// </summary>
    public string FormattedFileSize => FormatBytes(FileSize);

    /// <summary>
    /// Gets the formatted duration string (e.g., "01:23:45").
    /// </summary>
    public string FormattedDuration => Duration.ToString(@"hh\:mm\:ss");

    /// <summary>
    /// Gets the timestamp when metadata was loaded.
    /// </summary>
    public DateTime LoadedAt { get; init; }

    private static string FormatBytes(long bytes)
    {
        string[] sizes = { "B", "KB", "MB", "GB", "TB" };
        double len = bytes;
        int order = 0;
        while (len >= 1024 && order < sizes.Length - 1)
        {
            order++;
            len = len / 1024;
        }
        return $"{len:0.##} {sizes[order]}";
    }
}
