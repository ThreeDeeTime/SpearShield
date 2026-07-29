using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.Core.Models;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the Home page with video loading and metadata display.
/// </summary>
public sealed class HomePageViewModel : ViewModelBase
{
    private readonly IApplicationStateService _stateService;
    private readonly IVideoFileService _videoFileService;
    private readonly IVideoMetadataService _metadataService;
    private readonly ILogViewerService _logViewerService;
    private readonly ILogger<HomePageViewModel> _logger;

    private string _selectedFileName = "No file selected";
    private VideoMetadata? _videoMetadata;
    private bool _isLoading;
    private string _statusMessage = "Ready to select a video";

    /// <summary>
    /// Initializes a new instance of the <see cref="HomePageViewModel"/> class.
    /// </summary>
    /// <param name="stateService">The application state service.</param>
    /// <param name="videoFileService">The video file service.</param>
    /// <param name="metadataService">The video metadata service.</param>
    /// <param name="logViewerService">The log viewer service.</param>
    /// <param name="logger">The logger.</param>
    public HomePageViewModel(
        IApplicationStateService stateService,
        IVideoFileService videoFileService,
        IVideoMetadataService metadataService,
        ILogViewerService logViewerService,
        ILogger<HomePageViewModel> logger)
    {
        _stateService = stateService ?? throw new ArgumentNullException(nameof(stateService));
        _videoFileService = videoFileService ?? throw new ArgumentNullException(nameof(videoFileService));
        _metadataService = metadataService ?? throw new ArgumentNullException(nameof(metadataService));
        _logViewerService = logViewerService ?? throw new ArgumentNullException(nameof(logViewerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _stateService.StateChanged += (_, changedProperty) =>
        {
            if (changedProperty == "SelectedVideo")
            {
                UpdateSelectedFileInfo();
            }
        };

        _logger.LogInformation("HomePageViewModel initialized");
    }

    /// <summary>
    /// Gets the selected file name display text.
    /// </summary>
    public string SelectedFileName
    {
        get => _selectedFileName;
        private set => SetProperty(ref _selectedFileName, value);
    }

    /// <summary>
    /// Gets the current video metadata.
    /// </summary>
    public VideoMetadata? VideoMetadata
    {
        get => _videoMetadata;
        private set => SetProperty(ref _videoMetadata, value);
    }

    /// <summary>
    /// Gets whether metadata is currently loading.
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        private set => SetProperty(ref _isLoading, value);
    }

    /// <summary>
    /// Gets the current status message.
    /// </summary>
    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    /// <summary>
    /// Selects a video file and loads its metadata.
    /// </summary>
    /// <param name="filePath">The file path to select.</param>
    public async Task SelectVideoFileAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        try
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"File not found: {filePath}");
            }

            if (!_videoFileService.IsSupported(filePath))
            {
                throw new InvalidOperationException($"Unsupported file type: {Path.GetExtension(filePath)}");
            }

            IsLoading = true;
            StatusMessage = "Loading metadata...";

            var metadata = await _metadataService.ReadMetadataAsync(filePath);
            if (metadata == null)
            {
                throw new InvalidOperationException("Failed to read video metadata. Ensure FFprobe is installed and in PATH.");
            }

            VideoMetadata = metadata;
            _stateService.SetStatusMessage($"Video loaded: {Path.GetFileName(filePath)}");

            var logEntry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = "Information",
                Message = $"Video loaded: {Path.GetFileName(filePath)} ({metadata.FormattedFileSize})"
            };
            _logViewerService.AddLogEntry(logEntry);

            _logger.LogInformation($"Video metadata loaded: {filePath}");
            StatusMessage = "Video loaded successfully";
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error loading video: {ex.Message}");
            VideoMetadata = null;
            StatusMessage = $"Error: {ex.Message}";

            var errorEntry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = "Error",
                Message = ex.Message
            };
            _logViewerService.AddLogEntry(errorEntry);
        }
        finally
        {
            IsLoading = false;
        }
    }

    /// <summary>
    /// Unloads the current video.
    /// </summary>
    public void UnloadVideo()
    {
        VideoMetadata = null;
        SelectedFileName = "No file selected";
        StatusMessage = "Video unloaded";

        var logEntry = new LogEntry
        {
            Timestamp = DateTime.Now,
            Level = "Information",
            Message = "Video unloaded"
        };
        _logViewerService.AddLogEntry(logEntry);

        _logger.LogInformation("Video unloaded");
    }

    private void UpdateSelectedFileInfo()
    {
        var selectedVideo = _stateService.State.SelectedVideo;
        SelectedFileName = selectedVideo != null
            ? $"Selected: {selectedVideo.FileName}"
            : "No file selected";
    }
}
