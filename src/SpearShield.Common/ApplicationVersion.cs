namespace SpearShield.Common;

/// <summary>
/// Default implementation of <see cref="IApplicationVersion"/>.
/// </summary>
public sealed class ApplicationVersion : IApplicationVersion
{
    /// <summary>
    /// Gets the version string.
    /// </summary>
    public string Version => "0.1.0";

    /// <summary>
    /// Gets the application name.
    /// </summary>
    public string AppName => "SpearShield";
}
