using SpearShield.Common;
using Xunit;

namespace SpearShield.Tests;

/// <summary>
/// Unit tests for the ApplicationVersion class.
/// </summary>
public sealed class ApplicationVersionTests
{
    [Fact]
    public void Version_ReturnsCorrectVersion()
    {
        // Arrange
        var version = new ApplicationVersion();

        // Act
        var result = version.Version;

        // Assert
        Assert.Equal("0.1.0", result);
    }

    [Fact]
    public void AppName_ReturnsCorrectName()
    {
        // Arrange
        var version = new ApplicationVersion();

        // Act
        var result = version.AppName;

        // Assert
        Assert.Equal("SpearShield", result);
    }
}
