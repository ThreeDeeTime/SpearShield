using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SpearShield.App.Services;
using SpearShield.App.ViewModels;
using SpearShield.App.Views.Pages;
using SpearShield.Common;

namespace SpearShield.App;

/// <summary>
/// Main Avalonia application class for SpearShield.
/// </summary>
public partial class Application : Avalonia.Application
{
    private IServiceProvider? _serviceProvider;

    /// <summary>
    /// Initializes the application.
    /// </summary>
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    /// <summary>
    /// Called when the framework initialization is complete.
    /// </summary>
    public override void OnFrameworkInitializationCompleted()
    {
        InitializeServices();

        if (ApplicationLifetime is IClassicDesktopApplicationLifetime desktop)
        {
            var mainWindow = _serviceProvider?.GetRequiredService<MainWindow>();
            if (mainWindow != null)
            {
                desktop.MainWindow = mainWindow;
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Initializes the dependency injection container and services.
    /// </summary>
    private void InitializeServices()
    {
        var services = new ServiceCollection();

        // Configuration
        var configBuilder = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        var configuration = configBuilder.Build();
        services.AddSingleton<IConfiguration>(configuration);

        // Logging
        services.AddLogging(builder =>
        {
            builder
                .ClearProviders()
                .AddConsole()
                .SetMinimumLevel(LogLevel.Information);
        });

        // Application services
        services.AddSingleton<IApplicationVersion, ApplicationVersion>();
        services.AddSingleton<IApplicationStateService, ApplicationStateService>();
        services.AddSingleton<IVideoFileService, VideoFileService>();
        services.AddSingleton<IVideoMetadataService, FFmpegVideoMetadataService>();
        services.AddSingleton<ILogViewerService, LogViewerService>();
        services.AddSingleton<IThemeService, ThemeService>();
        services.Configure<ApplicationSettings>(configuration.GetSection("Application"));

        // ViewModels
        services.AddSingleton<MainWindowViewModel>();
        services.AddTransient<HomePageViewModel>();
        services.AddTransient<SettingsPageViewModel>();
        services.AddTransient<RecentProjectsPageViewModel>();
        services.AddTransient<LogViewerViewModel>();
        services.AddTransient<NavigationSidebarViewModel>();

        // Views
        services.AddTransient<HomePage>();
        services.AddTransient<SettingsPage>();
        services.AddTransient<RecentProjectsPage>();

        // UI
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();
    }

    /// <summary>
    /// Gets the service provider for the application.
    /// </summary>
    public IServiceProvider ServiceProvider => _serviceProvider ?? throw new InvalidOperationException("Service provider not initialized");
}
