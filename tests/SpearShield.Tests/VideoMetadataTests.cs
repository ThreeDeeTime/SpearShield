using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.Core.Models;
using Xunit;

namespace SpearShield.Tests;

/// <summary>
/// Tests for video metadata service and view models.
/// </summary>
public sealed class VideoMetadataTests
{
    [Fact]
    public void VideoMetadata_CalculatesEstimatedFrameCount()
    {
        // Arrange
        var metadata = new VideoMetadata
        {
            FilePath = "test.mp4",
            FileSize = 1024000,
            Duration = TimeSpan.FromSeconds(120),
            Width = 1920,
            Height = 1080,
            FramesPerSecond = 30.0,
            VideoCodec = "h264",
            VideoStreamCount = 1,
            AudioStreamCount = 1,
            LoadedAt = DateTime.Now
        };

        // Act
        var frameCount = metadata.EstimatedFrameCount;

        // Assert
        Assert.Equal(3600, frameCount); // 120 seconds * 30 fps
    }

    [Fact]
    public void VideoMetadata_FormatsBytesCorrectly()
    {
        // Arrange
        var metadata = new VideoMetadata
        {
            FilePath = "test.mp4",
            FileSize = 1073741824, // 1 GB
            Duration = TimeSpan.FromSeconds(60),
            Width = 1920,
            Height = 1080,
            FramesPerSecond = 30.0,
            VideoCodec = "h264",
            VideoStreamCount = 1,
            AudioStreamCount = 1,
            LoadedAt = DateTime.Now
        };

        // Act
        var formatted = metadata.FormattedFileSize;

        // Assert
        Assert.Contains("GB", formatted);
    }

    [Fact]
    public void VideoMetadata_FormatsResolutionCorrectly()
    {
        // Arrange
        var metadata = new VideoMetadata
        {
            FilePath = "test.mp4",
            FileSize = 1024000,
            Duration = TimeSpan.FromSeconds(60),
            Width = 1920,
            Height = 1080,
            FramesPerSecond = 30.0,
            VideoCodec = "h264",
            VideoStreamCount = 1,
            AudioStreamCount = 1,
            LoadedAt = DateTime.Now
        };

        // Act
        var resolution = metadata.Resolution;

        // Assert
        Assert.Equal("1920x1080", resolution);
    }
}
