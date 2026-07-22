namespace SpearShield.App.Services;

/// <summary>
/// Default implementation of <see cref="IVideoFileService"/>.
/// </summary>
public sealed class VideoFileService : IVideoFileService
{
    /// <summary>
    /// Supported video file extensions.
    /// </summary>
    private static readonly string[] Extensions = { ".mp4" };

    /// <summary>
    /// Gets supported video file extensions.
    /// </summary>
    public IReadOnlyList<string> SupportedExtensions => Extensions.AsReadOnly();

    /// <summary>
    /// Validates that a file is a supported video format.
    /// </summary>
    /// <param name="filePath">The file path to validate.</param>
    /// <returns>True if the file is supported; otherwise, false.</returns>
    public bool IsSupported(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return false;
        }

        var extension = Path.GetExtension(filePath).ToLowerInvariant();
        return SupportedExtensions.Contains(extension);
    }
}
