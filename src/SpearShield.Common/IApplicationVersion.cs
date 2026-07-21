namespace SpearShield.Common;

/// <summary>
/// Provides version information for the SpearShield application.
/// </summary>
public interface IApplicationVersion
{
    /// <summary>
    /// Gets the version string (e.g., "0.1.0").
    /// </summary>
    string Version { get; }

    /// <summary>
    /// Gets the application name.
    /// </summary>
    string AppName { get; }
}
