using System.ComponentModel;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.Core.Models;

namespace SpearShield.App.ViewModels;

/// <summary>
/// ViewModel for the Home page.
/// </summary>
public sealed class HomePageViewModel : ViewModelBase
{
    private readonly IApplicationStateService _stateService;
    private readonly IVideoFileService _videoFileService;
    private readonly ILogViewerService _logViewerService;
    private readonly ILogger<HomePageViewModel> _logger;
    private string _selectedFileName = "No file selected";

    /// <summary>
    /// Initializes a new instance of the <see cref="HomePageViewModel"/> class.
    /// </summary>
    /// <param name="stateService">The application state service.</param>
    /// <param name="videoFileService">The video file service.</param>
    /// <param name="logViewerService">The log viewer service.</param>
    /// <param name="logger">The logger.</param>
    public HomePageViewModel(
        IApplicationStateService stateService,
        IVideoFileService videoFileService,
        ILogViewerService logViewerService,
        ILogger<HomePageViewModel> logger)
    {
        _stateService = stateService ?? throw new ArgumentNullException(nameof(stateService));
        _videoFileService = videoFileService ?? throw new ArgumentNullException(nameof(videoFileService));
        _logViewerService = logViewerService ?? throw new ArgumentNullException(nameof(logViewerService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

        _stateService.StateChanged += (_, changedProperty) =>
        {
            if (changedProperty == "SelectedVideo")
            {
                UpdateSelectedFileName();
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
    /// Selects a video file.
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

            var fileInfo = new FileInfo(filePath);
            var selectedVideo = new SelectedVideo
            {
                FilePath = filePath,
                FileSize = fileInfo.Length,
                SelectedAt = DateTime.Now
            };

            _stateService.SetSelectedVideo(selectedVideo);
            _stateService.SetStatusMessage($"Video selected: {Path.GetFileName(filePath)}");

            var logEntry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = "Information",
                Message = $"Video selected: {Path.GetFileName(filePath)}"
            };
            _logViewerService.AddLogEntry(logEntry);

            _logger.LogInformation($"Video selected: {filePath}");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error selecting video: {ex.Message}");
            var errorEntry = new LogEntry
            {
                Timestamp = DateTime.Now,
                Level = "Error",
                Message = ex.Message
            };
            _logViewerService.AddLogEntry(errorEntry);
        }
    }

    private void UpdateSelectedFileName()
    {
        var selectedVideo = _stateService.State.SelectedVideo;
        SelectedFileName = selectedVideo != null
            ? $"Selected: {selectedVideo.FileName}"
            : "No file selected";
    }
}
