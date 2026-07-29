using System.Diagnostics;
using Microsoft.Extensions.Logging;
using SpearShield.Core.Models;

namespace SpearShield.App.Services;

/// <summary>
/// Video metadata service using FFmpeg for metadata extraction.
/// </summary>
public sealed class FFmpegVideoMetadataService : IVideoMetadataService
{
    private readonly ILogger<FFmpegVideoMetadataService> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="FFmpegVideoMetadataService"/> class.
    /// </summary>
    /// <param name="logger">The logger.</param>
    public FFmpegVideoMetadataService(ILogger<FFmpegVideoMetadataService> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Reads metadata from a video file using FFprobe.
    /// </summary>
    /// <param name="filePath">The path to the video file.</param>
    /// <returns>Video metadata, or null if reading fails.</returns>
    public async Task<VideoMetadata?> ReadMetadataAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("File path cannot be empty.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            _logger.LogWarning($"Video file not found: {filePath}");
            return null;
        }

        try
        {
            // Use ffprobe to extract metadata as JSON
            var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = "ffprobe",
                    Arguments = $"-v error -show_entries format=duration,size,bit_rate -show_entries stream=codec_type,codec_name,width,height,r_frame_rate -of csv=p=0 \"{filePath}\"",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                }
            };

            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (process.ExitCode != 0)
            {
                _logger.LogWarning($"FFprobe failed with exit code {process.ExitCode}");
                return null;
            }

            // Parse the output and extract metadata
            var metadata = ParseFFprobeOutput(filePath, output);
            if (metadata != null)
            {
                _logger.LogInformation($"Successfully read metadata from {Path.GetFileName(filePath)}");
            }

            return metadata;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error reading video metadata: {ex.Message}");
            return null;
        }
    }

    private static VideoMetadata? ParseFFprobeOutput(string filePath, string output)
    {
        try
        {
            var fileInfo = new FileInfo(filePath);
            var lines = output.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length == 0)
            {
                return null;
            }

            // Parse format line
            var formatLine = lines[0].Split(',');
            if (formatLine.Length < 3)
            {
                return null;
            }

            var durationStr = formatLine[0];
            var fileSizeStr = formatLine[1];
            var bitRateStr = formatLine[2];

            if (!double.TryParse(durationStr, out var durationSeconds))
            {
                durationSeconds = 0;
            }

            if (!long.TryParse(fileSizeStr, out var fileSize))
            {
                fileSize = fileInfo.Length;
            }

            if (!long.TryParse(bitRateStr, out var bitRate))
            {
                bitRate = 0;
            }

            // Parse stream lines
            int width = 0;
            int height = 0;
            double fps = 30.0;
            string videoCodec = "Unknown";
            int videoStreamCount = 0;
            int audioStreamCount = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                var streamLine = lines[i].Split(',');
                if (streamLine.Length < 2)
                {
                    continue;
                }

                var codecType = streamLine[0];
                var codecName = streamLine[1];

                if (codecType == "video")
                {
                    videoStreamCount++;
                    videoCodec = codecName;

                    if (streamLine.Length >= 5 && int.TryParse(streamLine[3], out var w) && int.TryParse(streamLine[4], out var h))
                    {
                        width = w;
                        height = h;
                    }

                    if (streamLine.Length >= 6)
                    {
                        var fpsStr = streamLine[5];
                        if (fpsStr.Contains('/'))
                        {
                            var parts = fpsStr.Split('/');
                            if (parts.Length == 2 && double.TryParse(parts[0], out var num) && double.TryParse(parts[1], out var den))
                            {
                                fps = num / den;
                            }
                        }
                        else if (double.TryParse(fpsStr, out var fpsValue))
                        {
                            fps = fpsValue;
                        }
                    }
                }
                else if (codecType == "audio")
                {
                    audioStreamCount++;
                }
            }

            return new VideoMetadata
            {
                FilePath = filePath,
                FileSize = fileSize > 0 ? fileSize : fileInfo.Length,
                Duration = TimeSpan.FromSeconds(durationSeconds),
                Width = width,
                Height = height,
                FramesPerSecond = fps,
                VideoCodec = videoCodec,
                Bitrate = bitRate > 0 ? bitRate : null,
                VideoStreamCount = videoStreamCount,
                AudioStreamCount = audioStreamCount,
                LoadedAt = DateTime.Now
            };
        }
        catch (Exception ex)
        {
            // Log parsing error but don't throw
            return null;
        }
    }
}
