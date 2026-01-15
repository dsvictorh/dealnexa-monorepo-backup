using DealNexa.Net.Sdk.Logging.Configuration;
using DealNexa.Net.Sdk.Logging.Serilog;
using DealNexa.Net.Sdk.Service.Abstractions;
using DealNexa.Net.Sdk.Service.Constants.Defaults;
using DealNexa.Net.Sdk.Service.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Serilog;

//using DealNexa.Net.Sdk.Service.Integrations.Aws;
//using DealNexa.Net.Sdk.Service.Integrations.Aws.Events;
//using DealNexa.Net.Sdk.Service.Integrations.Aws.Sqs;
//using DealNexa.Net.Sdk.Service.Integrations.Aws.Sqs.Messages;
//using DealNexa.Net.Sdk.Service.Integrations.Salesforce;

namespace DealNexa.Net.Sdk.Service.Extensions;

//TODO: Remove commented code that shows how to add external API services once those are moved to separate packages

/// <summary>
///     Provides extension methods for <see cref="IServiceCollection" /> to add configuration, logging, and external API
///     services.
/// </summary>
public static class CoreServiceCollectionExtensions
{
    /// <summary>
    ///     Binds application settings of the specified type to the service collection.
    /// </summary>
    /// <typeparam name="TS">The type of application settings derived from <see cref="AppSettingsBase" />.</typeparam>
    /// <param name="services">The service collection to which the settings will be added.</param>
    /// <param name="configuration">The configuration object from which settings will be retrieved.</param>
    /// <returns>The updated <see cref="IServiceCollection" /> instance.</returns>
    public static IServiceCollection BindApplicationSettings<TS>(this IServiceCollection services,
        IConfigurationRoot configuration) where TS : AppSettingsBase
    {
        services.AddSingleton<IConfiguration>(configuration);
        var appSettingsSectionName = typeof(TS).Name;
        services.Configure<TS>(configuration.GetSection(appSettingsSectionName));
        return services;
    }

    /// <summary>
    ///     Adds logging services, including Serilog, to the service collection.
    /// </summary>
    /// <typeparam name="TS">The type of application settings derived from <see cref="AppSettingsBase" />.</typeparam>
    /// <param name="services">The service collection to which the logging services will be added.</param>
    /// <param name="configuration">The configuration object from which logging settings will be retrieved.</param>
    /// <returns>The updated <see cref="IServiceCollection" /> instance.</returns>
    /// <exception cref="ConfigurationException">
    ///     Thrown when app settings or logging settings are not provided in the
    ///     configuration.
    /// </exception>
    public static IServiceCollection BindLoggingServices<TS>(this IServiceCollection services,
        IConfigurationRoot configuration) where TS : AppSettingsBase
    {
        const string loggingSettingsSectionName = ConfigurationDefaults.SectionLoggingSettings;
        var appSettingsSectionName = typeof(TS).Name;

        // Bind application and logging settings
        services.BindApplicationSettings<TS>(configuration);
        services.Configure<LoggingSettings>(configuration.GetSection(loggingSettingsSectionName).Bind);

        // Initialize Serilog logger configuration
        var loggerConfiguration = new LoggerConfiguration().ReadFrom.Configuration(configuration);

        // Resolve app and logging settings
        var appSettings = configuration.GetSection(appSettingsSectionName).Get<TS>()
                          ?? throw new ConfigurationException(
                              "AppSettings must be provided in the configuration.");

        var loggingSettings = configuration.GetSection(loggingSettingsSectionName).Get<LoggingSettings>()
                              ?? throw new ConfigurationException(
                                  "LoggingSettings must be provided in the configuration.");

        // Ensure LoggingSettings inherits from AppSettings where values are missing
        if (string.IsNullOrWhiteSpace(loggingSettings.AppName)) loggingSettings.AppName = appSettings.AppName;
        if (string.IsNullOrWhiteSpace(loggingSettings.AppEnvironment))
            loggingSettings.AppEnvironment = appSettings.AppEnvironment;
        if (string.IsNullOrWhiteSpace(loggingSettings.AppService)) loggingSettings.AppService = appSettings.AppService;

        // Configure the logger using the resolved settings
        var configuredMainLogger = LoggerConfigurator.SetupLogging(loggerConfiguration, loggingSettings).CreateLogger();

        // Add Serilog to the logging pipeline
        services.AddLogging(loggingBuilder => loggingBuilder.AddSerilog(configuredMainLogger));

        return services;
    }

    ///// <summary>
    /////     Registers Salesforce external API services in the service collection.
    ///// </summary>
    ///// <param name="services">The service collection to which the external API services will be added.</param>
    ///// <param name="configuration">The configuration object from which API settings will be retrieved.</param>
    ///// <returns>The updated <see cref="IServiceCollection" /> instance.</returns>
    //public static IServiceCollection AddSalesforceServices(this IServiceCollection services,
    //    IConfigurationRoot configuration)
    //{
    //    services.Configure<SalesforceApiSettings>(configuration.GetSection("SalesforceApiSettings").Bind);
    //    // Register SalesforceApiClient
    //    services.AddSingleton<SalesforceApiClient>(provider =>
    //    {
    //        var settings = provider.GetRequiredService<IOptions<SalesforceApiSettings>>().Value;
    //        var logger = provider.GetRequiredService<ILogger<SalesforceApiClient>>();
    //        return new SalesforceApiClient(settings, logger);
    //    });

    //    return services;
    //}

    ///// <summary>
    /////     Registers AWS services in the service collection.
    ///// </summary>
    ///// <param name="services">The service collection to which the external API services will be added.</param>
    ///// <param name="configuration">The configuration object from which API settings will be retrieved.</param>
    ///// <returns>The updated <see cref="IServiceCollection" /> instance.</returns>
    //public static IServiceCollection AddAwsServices(this IServiceCollection services,
    //    IConfigurationRoot configuration)
    //{
    //    services.Configure<AwsIntegrationSettings>(configuration.GetSection("AwsIntegrationSettings").Bind);
    //    // Register AWS services
    //    services.AddSingleton<AwsSqsClient>(provider =>
    //    {
    //        var settings = provider.GetRequiredService<IOptions<AwsIntegrationSettings>>().Value;
    //        var logger = provider.GetRequiredService<ILogger<AwsSqsClient>>();
    //        return new AwsSqsClient(settings, logger);
    //    });
    //    // Register SqsMessenger
    //    services.AddSingleton<SqsMessenger>(provider =>
    //    {
    //        var sqsClient = provider.GetRequiredService<AwsSqsClient>();
    //        var logger = provider.GetRequiredService<ILogger<SqsMessenger>>();
    //        return new SqsMessenger(sqsClient, logger);
    //    });
    //    // Register EventTrackerApiClient
    //    services.AddSingleton<EventTrackerApiClient>(provider =>
    //    {
    //        var settings = provider.GetRequiredService<IOptions<AwsIntegrationSettings>>().Value;
    //        var logger = provider.GetRequiredService<ILogger<EventTrackerApiClient>>();
    //        return new EventTrackerApiClient(settings, logger);
    //    });

    //    return services;
    //}
}
