using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.App.ViewModels;
using SpearShield.Core.Models;
using Xunit;

namespace SpearShield.Tests;

/// <summary>
/// Tests for application services and view models.
/// </summary>
public sealed class ApplicationServicesTests
{
    [Fact]
    public void ApplicationStateService_SetsAndRetrievesState()
    {
        // Arrange
        var service = new ApplicationStateService();

        // Act
        service.SetCurrentPage("Settings");

        // Assert
        Assert.Equal("Settings", service.State.CurrentPage);
    }

    [Fact]
    public void ApplicationStateService_RaisesStateChanged()
    {
        // Arrange
        var service = new ApplicationStateService();
        var stateChangedCalled = false;

        service.StateChanged += (_, _) =>
        {
            stateChangedCalled = true;
        };

        // Act
        service.SetCurrentPage("Home");

        // Assert
        Assert.True(stateChangedCalled);
    }

    [Fact]
    public void VideoFileService_ValidatesSupported()
    {
        // Arrange
        var service = new VideoFileService();

        // Act
        var isSupportedMp4 = service.IsSupported("video.mp4");
        var isSupportedAvi = service.IsSupported("video.avi");

        // Assert
        Assert.True(isSupportedMp4);
        Assert.False(isSupportedAvi);
    }

    [Fact]
    public void ThemeService_ReturnsCurrentTheme()
    {
        // Arrange
        var service = new ThemeService();

        // Act
        var currentTheme = service.CurrentTheme;

        // Assert
        Assert.Equal("Dark", currentTheme);
    }

    [Fact]
    public void LogViewerService_AddsLogEntries()
    {
        // Arrange
        var service = new LogViewerService();
        var entry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Level = "Information",
            Message = "Test message"
        };

        // Act
        service.AddLogEntry(entry);

        // Assert
        Assert.Single(service.LogEntries);
        Assert.Equal("Test message", service.LogEntries[0].Message);
    }

    [Fact]
    public void LogViewerService_ClearsLogs()
    {
        // Arrange
        var service = new LogViewerService();
        var entry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Level = "Information",
            Message = "Test message"
        };
        service.AddLogEntry(entry);

        // Act
        service.ClearLogs();

        // Assert
        Assert.Empty(service.LogEntries);
    }
}
