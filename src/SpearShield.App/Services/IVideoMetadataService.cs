namespace SpearShield.App.Services;

/// <summary>
/// Service for reading video file metadata.
/// </summary>
public interface IVideoMetadataService
{
    /// <summary>
    /// Reads metadata from a video file asynchronously.
    /// </summary>
    /// <param name="filePath">The path to the video file.</param>
    /// <returns>Video metadata, or null if reading fails.</returns>
    Task<SpearShield.Core.Models.VideoMetadata?> ReadMetadataAsync(string filePath);
}
