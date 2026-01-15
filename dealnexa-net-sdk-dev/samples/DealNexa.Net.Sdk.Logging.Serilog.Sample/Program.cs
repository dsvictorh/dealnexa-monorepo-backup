using DealNexa.Net.Sdk.Logging.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

// Use Microsoft ILogger<T> instead of Serilog ILogger


namespace DealNexa.Net.Sdk.Logging.Serilog.Sample;

internal class Program
{
    private static void Main(string[] args)
    {
        // Build Host with dependency injection, configuration, and Serilog
        var host = CreateHostBuilder(args).Build();

        // Run the application
        var app = host.Services.GetRequiredService<Application>();
        app.Run();
    }

    /// <summary>
    ///     Configures the host, dependency injection, and logging.
    /// </summary>
    /// <param name="args">Command-line arguments</param>
    /// <returns>A configured host builder</returns>
    public static IHostBuilder CreateHostBuilder(string[] args)
    {
        return Host.CreateDefaultBuilder(args)
            .ConfigureAppConfiguration((context, config) =>
            {
                // Add appsettings.json to the configuration
                config.AddJsonFile("appsettings.json", false, true);
            })
            .ConfigureServices((context, services) =>
            {
                // Add the Application class to the DI container
                services.AddSingleton<Application>();

                // Configure LoggingSettings from appsettings.json
                var loggingSettings = new LoggingSettings();
                context.Configuration.GetSection("Logging").Bind(loggingSettings);

                // Configure Serilog using LoggerConfigurator
                var loggerConfiguration = new LoggerConfiguration();
                LoggerConfigurator.SetupLogging(loggerConfiguration, loggingSettings);
                Log.Logger = loggerConfiguration.CreateLogger();

                // Register Microsoft ILogger<T> using Serilog and remove default console logging
                services.AddLogging(loggingBuilder =>
                {
                    loggingBuilder.ClearProviders(); // This removes the default console logger to avoid duplicate logs
                    loggingBuilder.AddSerilog(Log.Logger, true); // Add Serilog
                });
            })
            .UseConsoleLifetime();
        // Ensures the application runs as a console app
    }
}

/// <summary>
///     Represents the application logic and uses dependency injection.
/// </summary>
public class Application
{
    private readonly ILogger<Application> _logger;

    public Application(ILogger<Application> logger)
    {
        _logger = logger;
    }

    /// <summary>
    ///     Main application logic.
    /// </summary>
    public void Run()
    {
        _logger.LogInformation("Application is starting up...");

        try
        {
            // Simulate some work
            _logger.LogInformation("Running application logic...");
            Console.WriteLine("Connecting with NASA..");

            // Simulate a warning
            _logger.LogWarning("This is a warning example!");

            // Simulate an error
            throw new Exception("Simulated error for logging.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while running the application.");
        }
        finally
        {
            _logger.LogInformation("Application is shutting down.");
            Log.CloseAndFlush();
        }
    }
}
