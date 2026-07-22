using Avalonia.Controls;
using SpearShield.App.ViewModels;

namespace SpearShield.App.Views.Pages;

/// <summary>
/// Home page for the SpearShield application.
/// </summary>
public partial class HomePage : UserControl
{
    private readonly HomePageViewModel _viewModel;

    /// <summary>
    /// Initializes a new instance of the <see cref="HomePage"/> class.
    /// </summary>
    public HomePage()
    {
        InitializeComponent();

        // Resolve ViewModel from the service container
        // Note: In a real app with dependency injection, this would be injected
        // For now, we'll create a basic instance
        var dummyViewModel = new HomePageViewModel(
            new Services.ApplicationStateService(),
            new Services.VideoFileService(),
            new Services.LogViewerService(),
            null!);
        _viewModel = dummyViewModel;
        DataContext = _viewModel;
    }

    private async void OnSelectFileClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel == null)
        {
            return;
        }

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
}
