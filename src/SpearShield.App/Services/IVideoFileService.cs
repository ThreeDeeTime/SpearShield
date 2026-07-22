namespace SpearShield.App.Services;

/// <summary>
/// Manages video file selection and session memory.
/// </summary>
public interface IVideoFileService
{
    /// <summary>
    /// Gets supported video file extensions.
    /// </summary>
    IReadOnlyList<string> SupportedExtensions { get; }

    /// <summary>
    /// Validates that a file is a supported video format.
    /// </summary>
    /// <param name="filePath">The file path to validate.</param>
    /// <returns>True if the file is supported; otherwise, false.</returns>
    bool IsSupported(string filePath);
}
