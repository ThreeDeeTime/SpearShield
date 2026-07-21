using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
            desktop.MainWindow = new MainWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    /// <summary>
    /// Initializes the dependency injection container and services.
    /// </summary>
    private void InitializeServices()
    {
        var services = new ServiceCollection();

        // Configure logging
        services.AddLogging(builder =>
        {
            builder
                .ClearProviders()
                .AddConsole()
                .SetMinimumLevel(LogLevel.Information);
        });

        // Configure application version
        services.AddSingleton<IApplicationVersion, ApplicationVersion>();

        _serviceProvider = services.BuildServiceProvider();
    }

    /// <summary>
    /// Gets the service provider for the application.
    /// </summary>
    public IServiceProvider ServiceProvider => _serviceProvider ?? throw new InvalidOperationException("Service provider not initialized");
}
