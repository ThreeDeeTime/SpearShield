using Avalonia.Controls;
using Microsoft.Extensions.Logging;
using SpearShield.App.ViewModels;

namespace SpearShield.App.Views.Pages;

/// <summary>
/// Home page for the SpearShield application.
/// </summary>
public partial class HomePage : UserControl
{
    private readonly HomePageViewModel _viewModel;
    private readonly ILogger<HomePage>? _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="HomePage"/> class.
    /// </summary>
    /// <param name="viewModel">The home page view model.</param>
    /// <param name="logger">The logger.</param>
    public HomePage(HomePageViewModel viewModel, ILogger<HomePage>? logger = null)
    {
        _viewModel = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        _logger = logger;

        InitializeComponent();
        DataContext = _viewModel;

        // Subscribe to view model property changes
        _viewModel.PropertyChanged += (_, e) =>
        {
            switch (e.PropertyName)
            {
                case nameof(HomePageViewModel.VideoMetadata):
                    UpdateMetadataDisplay();
                    break;
                case nameof(HomePageViewModel.IsLoading):
                    UpdateLoadingState();
                    break;
                case nameof(HomePageViewModel.StatusMessage):
                    UpdateStatusDisplay();
                    break;
            }
        };
    }

    private void OnSelectFileClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _ = SelectVideoFileAsync();
    }

    private async Task SelectVideoFileAsync()
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
        {
            _logger?.LogWarning("Could not get top level for file picker");
            return;
        }

        try
        {
            var files = await topLevel.StorageProvider.OpenFilePickerAsync(new Avalonia.Platform.Storage.FilePickerOpenOptions
            {
                Title = "Select Video File",
                AllowMultiple = false,
                FileTypeFilter = new[]
                {
                    new Avalonia.Platform.Storage.FilePickerFileType("MP4 Videos") { Patterns = new[] { "*.mp4" } }
                }
            });

            if (files.Count > 0)
            {
                await _viewModel.SelectVideoFileAsync(files[0].Path.LocalPath);
            }
        }
        catch (Exception ex)
        {
            _logger?.LogError($"Error in file picker: {ex.Message}");
        }
    }

    private void OnUnloadClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _viewModel.UnloadVideo();
    }

    private void UpdateMetadataDisplay()
    {
        var metadataPanel = this.FindControl<StackPanel>("MetadataPanel");
        var filenameValue = this.FindControl<TextBlock>("FilenameValue");
        var resolutionValue = this.FindControl<TextBlock>("ResolutionValue");
        var dimensionsValue = this.FindControl<TextBlock>("DimensionsValue");
        var fpsValue = this.FindControl<TextBlock>("FpsValue");
        var durationValue = this.FindControl<TextBlock>("DurationValue");
        var codecValue = this.FindControl<TextBlock>("CodecValue");
        var fileSizeValue = this.FindControl<TextBlock>("FileSizeValue");
        var streamsValue = this.FindControl<TextBlock>("StreamsValue");

        if (_viewModel.VideoMetadata != null)
        {
            if (filenameValue != null) filenameValue.Text = _viewModel.VideoMetadata.FileName;
            if (resolutionValue != null) resolutionValue.Text = _viewModel.VideoMetadata.Resolution;
            if (dimensionsValue != null) dimensionsValue.Text = $"{_viewModel.VideoMetadata.Width}x{_viewModel.VideoMetadata.Height}";
            if (fpsValue != null) fpsValue.Text = $"{_viewModel.VideoMetadata.FramesPerSecond:F2}";
            if (durationValue != null) durationValue.Text = _viewModel.VideoMetadata.FormattedDuration;
            if (codecValue != null) codecValue.Text = _viewModel.VideoMetadata.VideoCodec;
            if (fileSizeValue != null) fileSizeValue.Text = _viewModel.VideoMetadata.FormattedFileSize;
            if (streamsValue != null) streamsValue.Text = $"{_viewModel.VideoMetadata.VideoStreamCount}V, {_viewModel.VideoMetadata.AudioStreamCount}A";
            if (metadataPanel != null) metadataPanel.IsVisible = true;
        }
        else
        {
            if (metadataPanel != null) metadataPanel.IsVisible = false;
        }
    }

    private void UpdateLoadingState()
    {
        var loadingPanel = this.FindControl<StackPanel>("LoadingPanel");
        var selectButton = this.FindControl<Button>("SelectFileButton");

        if (loadingPanel != null) loadingPanel.IsVisible = _viewModel.IsLoading;
        if (selectButton != null) selectButton.IsEnabled = !_viewModel.IsLoading;
    }

    private void UpdateStatusDisplay()
    {
        var statusBlock = this.FindControl<TextBlock>("StatusBlock");
        if (statusBlock != null) statusBlock.Text = _viewModel.StatusMessage;
    }
}
