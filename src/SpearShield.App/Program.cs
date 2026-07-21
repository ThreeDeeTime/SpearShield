using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SpearShield.Common;

namespace SpearShield.App;

internal sealed class Program
{
    /// <summary>
    /// Application entry point.
    /// </summary>
    [STAThread]
    public static int Main(string[] args)
    {
        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
            return 0;
        }
        catch (Exception ex)
        {
            System.Console.Error.WriteLine($"Fatal error: {ex.Message}");
            System.Console.Error.WriteLine(ex.StackTrace);
            return 1;
        }
    }

    /// <summary>
    /// Configures and builds the Avalonia application.
    /// </summary>
    /// <returns>The configured AppBuilder instance.</returns>
    private static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<Application>()
            .UsePlatformDetect()
            .WithInterFont();
}
