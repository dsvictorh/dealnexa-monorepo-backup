using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using DealNexa.Net.Sdk.Basics.Sys;
using DealNexa.Net.Sdk.Logging.Configuration;
using DealNexa.Net.Sdk.Logging.Exceptions;
using DealNexa.Net.Sdk.Logging.Serilog.Sensitive;
using Serilog;
using Serilog.Events;
using Serilog.Formatting.Json;
using Serilog.Sinks.Grafana.Loki;
using Serilog.Templates;
using Serilog.Templates.Themes;

namespace DealNexa.Net.Sdk.Logging.Serilog;

/// <summary>
///     Configures logging using Serilog, including Console, File, and Loki sinks.
/// </summary>
public static class LoggerConfigurator
{
    /// <summary>
    ///     Configures the logging settings based on the provided logger configuration and logging settings.
    /// </summary>
    /// <param name="loggerConfiguration">The logger configuration to be modified.</param>
    /// <param name="loggingSettings">Settings that define how logging should be configured.</param>
    /// <returns>A configured <see cref="LoggerConfiguration" /> instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown if loggerConfiguration or loggingSettings are null.</exception>
    public static LoggerConfiguration SetupLogging(LoggerConfiguration loggerConfiguration,
        LoggingSettings loggingSettings)
    {
        if (loggerConfiguration == null)
            throw new ArgumentNullException(nameof(loggerConfiguration), "Logger configuration cannot be null.");
        if (loggingSettings == null)
            throw new ArgumentNullException(nameof(loggingSettings), "Logging settings cannot be null.");

        // Set global log level to DEBUG for the root logger
        loggerConfiguration.MinimumLevel.Debug();

        ValidateRequiredSettings(loggingSettings);

        var application = (loggingSettings.AppName ?? string.Empty).ToLowerInvariant();
        var environment = ValidateAndNormalizeEnvironment(loggingSettings.AppEnvironment);
        var service = (loggingSettings.AppService ?? string.Empty).ToLowerInvariant();

        // Configure sensitive data protection (applies to ALL sinks)
        if (loggingSettings.SensitiveData?.Enabled == true)
        {
            var redactor = new SensitiveValueRedactor(
                loggingSettings.SensitiveData.PropertyNamesToRedact,
                loggingSettings.SensitiveData.RedactionText,
                loggingSettings.SensitiveData.EnablePatternRedactionInStrings);

            loggerConfiguration
                .Destructure.With(new MaskingDestructuringPolicy(redactor))
                .Enrich.With(new SensitiveDataEnricher(redactor));
        }

        // Configure Console Logger if enabled
        if (loggingSettings.ConsoleLogger.LogEnabled)
            ConfigureConsoleLoggerSink(loggerConfiguration, loggingSettings);

        // Configure File Logger if enabled
        if (loggingSettings.FileLogger.LogEnabled)
            ConfigureFileLoggerSink(loggerConfiguration, loggingSettings, application);

        // Configure Loki Logger if enabled
        if (loggingSettings.LokiLogger.LogEnabled)
            ConfigureLokiLoggerSink(loggerConfiguration, loggingSettings, application, environment, service, true);

        return loggerConfiguration;
    }

    /// <summary>
    ///     Sets up logging using default <see cref="LoggerConfiguration" /> and specified logging settings.
    /// </summary>
    /// <param name="loggingSettings">Settings that define how logging should be configured.</param>
    /// <returns>A configured <see cref="LoggerConfiguration" /> instance.</returns>
    public static LoggerConfiguration SetupLogging(LoggingSettings loggingSettings)
    {
        var loggerConfiguration = new LoggerConfiguration();
        return SetupLogging(loggerConfiguration, loggingSettings);
    }

    /// <summary>
    ///     Configures the Console logger sink based on the provided logging settings.
    /// </summary>
    /// <param name="loggerConfiguration">The logger configuration to be modified.</param>
    /// <param name="loggingSettings">Settings that define the Console logger behavior.</param>
    private static void ConfigureConsoleLoggerSink(LoggerConfiguration loggerConfiguration,
        LoggingSettings loggingSettings)
    {
        var theme = GetTemplateTheme(loggingSettings.ConsoleLogger.Theme);
        var consoleLogLevel = ConvertToLogLevel(loggingSettings.ConsoleLogger.LogLevel);
        loggerConfiguration.WriteTo.Console(
            ValidateMsgFormat(loggingSettings.ConsoleLogger.LogMsgFormat, theme),
            consoleLogLevel);
    }

    /// <summary>
    ///     Configures the File logger sink based on the provided logging settings.
    /// </summary>
    /// <param name="loggerConfiguration">The logger configuration to be modified.</param>
    /// <param name="loggingSettings">Settings that define the File logger behavior.</param>
    /// <param name="appName">The name of the application, used for file naming.</param>
    private static void ConfigureFileLoggerSink(LoggerConfiguration loggerConfiguration,
        LoggingSettings loggingSettings, string appName)
    {
        var fileLogLevel = ConvertToLogLevel(loggingSettings.FileLogger.LogLevel);
        var logFileName = !string.IsNullOrWhiteSpace(loggingSettings.FileLogger.LogFileName)
            ? loggingSettings.FileLogger.LogFileName
            : $"{appName.ToLower()}.log";

        if (!FilePathUtils.IsValidPath(loggingSettings.FileLogger.LogFolder))
        {
            Trace.WriteLine(
                $"Invalid path detected configuring log folder '{loggingSettings.FileLogger.LogFolder}'.");
            throw new FatalLoggingException(
                $"Invalid path detected configuring log folder '{loggingSettings.FileLogger.LogFolder}'.");
        }

        var logFilePath = Path.Combine(loggingSettings.FileLogger.LogFolder, logFileName);
        loggerConfiguration.WriteTo.File(
            ValidateMsgFormat(loggingSettings.FileLogger.LogMsgFormat),
            logFilePath,
            fileLogLevel,
            loggingSettings.FileLogger.LogFileMaxBytes,
            rollOnFileSizeLimit: loggingSettings.FileLogger.LogFileMaxBytes > 0,
            retainedFileCountLimit: loggingSettings.FileLogger.LogFileBackupCount
        );
    }

    /// <summary>
    ///     Configures the Loki logger sink based on the provided logging settings.
    /// </summary>
    /// <param name="loggerConfiguration">The logger configuration to be modified.</param>
    /// <param name="loggingSettings">Settings that define the Loki logger behavior.</param>
    /// <param name="appName">The name of the application, used in Loki labels.</param>
    /// <param name="appEnvironment">The application environment, used in Loki labels.</param>
    /// <param name="appService">The service name of the application, used in Loki labels (optional).</param>
    /// <param name="enforceLoki">Indicates if a fatal exception is thrown if Loki fails to initialize.</param>
    private static void ConfigureLokiLoggerSink(LoggerConfiguration loggerConfiguration,
        LoggingSettings loggingSettings, string appName, string appEnvironment, string? appService = null,
        bool enforceLoki = false)
    {
        try
        {
            var lokiLogLevel = ConvertToLogLevel(loggingSettings.LokiLogger.LogLevel);
            var currentHost = GetHostName(loggingSettings.LokiLogger.LokiCustomHostLabel);
            var env = ValidateAndNormalizeEnvironment(appEnvironment);
            var lokiCredentials = PrepareLokiCredentials(loggingSettings.LokiLogger.LokiUsername,
                loggingSettings.LokiLogger.LokiPassword);

            var lokiLabels = PrepareMainLokiLabels(currentHost, appName, env, appService);
            var lokiUrl = ValidateLokiUrl(loggingSettings.LokiLogger.LokiBaseUrl);

            loggerConfiguration.WriteTo.GrafanaLoki(
                lokiUrl,
                lokiLabels,
                credentials: lokiCredentials,
                textFormatter: new JsonFormatter(),
                tenant: string.IsNullOrWhiteSpace(loggingSettings.LokiLogger.LokiTenant)
                    ? null
                    : loggingSettings.LokiLogger.LokiTenant,
                restrictedToMinimumLevel: lokiLogLevel,
                useInternalTimestamp: true
            );
        }
        catch (Exception ex)
        {
            if (enforceLoki)
            {
                Trace.WriteLine($"Error initializing Loki logger: {ex.Message}. Throwing FatalLoggingException.");
                throw new FatalLoggingException(
                    "Fatal error initializing Loki logger.", ex);
            }

            Trace.WriteLine($"Loki logging is not configured: {ex.Message}");
        }
    }

    /// <summary>
    ///     Validates the message format for logging.
    /// </summary>
    /// <param name="msgFormat">The custom message format.</param>
    /// <param name="theme">Optional. The template theme. If not specified, no theme is applied.</param>
    /// <returns>An <see cref="ExpressionTemplate" /> object containing the validated format.</returns>
    private static ExpressionTemplate ValidateMsgFormat(string msgFormat, TemplateTheme? theme = null)
    {
        return CustomExpressionFormatter.GetFormat(!string.IsNullOrWhiteSpace(msgFormat)
            ? msgFormat
            : LoggerSettingsBase.DefaultLogMsgFormat, theme);
    }

    /// <summary>
    ///     Converts a string log level to <see cref="LogEventLevel" />.
    ///     Falls back to a default log level if the input is invalid.
    /// </summary>
    /// <param name="logLevel">The log level as a string.</param>
    /// <returns>The corresponding <see cref="LogEventLevel" />, or the default level if the input is invalid.</returns>
    private static LogEventLevel ConvertToLogLevel(string logLevel)
    {
        return TryParseLogLevel(logLevel)
               ?? TryParseLogLevel(LoggerSettingsBase.DefaultLogLevel)
               ?? LogEventLevel.Information; // Falls back to Information if both are invalid
    }

    /// <summary>
    ///     Tries to parse the log level from a string representation.
    /// </summary>
    /// <param name="logLevel">The log level as a string.</param>
    /// <returns>
    ///     A nullable <see cref="LogEventLevel" /> that corresponds to the input string. Returns null if the input is
    ///     invalid or unrecognized.
    /// </returns>
    private static LogEventLevel? TryParseLogLevel(string logLevel)
    {
        if (string.IsNullOrWhiteSpace(logLevel))
            return null;

        return logLevel.Trim().ToUpper() switch
        {
            "VERBOSE" => LogEventLevel.Verbose,
            "DEBUG" => LogEventLevel.Debug,
            "INFO" => LogEventLevel.Information,
            "WARNING" => LogEventLevel.Warning,
            "ERROR" => LogEventLevel.Error,
            "CRITICAL" or "FATAL" => LogEventLevel.Fatal,
            _ => null
        };
    }

    /// <summary>
    ///     Retrieves the appropriate template theme based on the theme name.
    /// </summary>
    /// <param name="themeName">The name of the theme.</param>
    /// <returns>The corresponding <see cref="TemplateTheme" /> object or null if no match is found.</returns>
    private static TemplateTheme? GetTemplateTheme(string themeName)
    {
        return themeName.Trim().ToLower() switch
        {
            "literate" => TemplateTheme.Literate,
            "code" => TemplateTheme.Code,
            "grayscale" => TemplateTheme.Grayscale,
            _ => null // Fallback to no theme
        };
    }

    /// <summary>
    ///     Prepares Loki credentials if the username is not null or whitespace.
    /// </summary>
    /// <param name="username">The username for Loki authentication.</param>
    /// <param name="password">The password for Loki authentication.</param>
    /// <returns>
    ///     A <see cref="LokiCredentials" /> object if the username is valid; otherwise, null.
    /// </returns>
    private static LokiCredentials? PrepareLokiCredentials(string username, string password)
    {
        return string.IsNullOrWhiteSpace(username)
            ? null
            : new LokiCredentials
            {
                Login = username,
                Password = password
            };
    }

    /// <summary>
    ///     Prepares the list of main Loki labels used in log entries.
    /// </summary>
    /// <param name="host">The host name or IP address.</param>
    /// <param name="application">The name of the application.</param>
    /// <param name="env">The environment in which the application is running.</param>
    /// <param name="service">The service name of the application (optional).</param>
    /// <returns>A list of <see cref="LokiLabel" /> containing the main labels.</returns>
    private static List<LokiLabel> PrepareMainLokiLabels(string host, string application, string env,
        string? service = null)
    {
        var labels = new List<LokiLabel>
        {
            new() { Key = "host", Value = host.ToLower() },
            new() { Key = "application", Value = application.ToLower() },
            new() { Key = "environment", Value = env.ToLower() }
        };
        if (!string.IsNullOrWhiteSpace(service))
            labels.Add(new LokiLabel { Key = "service", Value = service.ToLower() });
        return labels;
    }

    /// <summary>
    ///     Validates and normalizes the environment name.
    /// </summary>
    /// <param name="environment">The environment name as a string.</param>
    /// <returns>A normalized environment name.</returns>
    /// <exception cref="ArgumentException">Thrown if the environment name is invalid.</exception>
    private static string ValidateAndNormalizeEnvironment(string environment)
    {
        var validEnvironments = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "production", "prod" },
            { "uat", "uat" },
            { "staging", "stg" },
            { "qa", "qa" },
            { "testing", "qa" },
            { "development", "dev" }
        };

        if (validEnvironments.TryGetValue(environment.ToLower(), out var normalizedEnv))
            return normalizedEnv;

        if (validEnvironments.ContainsValue(environment.ToLower()))
            return environment.ToLower();

        throw new ArgumentException(
            $"Invalid environment value: {environment}. Must be one of [{string.Join(", ", validEnvironments.Keys)}]");
    }

    /// <summary>
    ///     Validates a given Loki URL.
    /// </summary>
    /// <param name="url">The URL string to validate.</param>
    /// <returns>The validated URL string.</returns>
    /// <exception cref="ArgumentException">Thrown if the URL is invalid.</exception>
    private static string ValidateLokiUrl(string url)
    {
        if (Uri.TryCreate(url, UriKind.Absolute, out var parsedUrl) &&
            !string.IsNullOrWhiteSpace(parsedUrl.Scheme) &&
            !string.IsNullOrWhiteSpace(parsedUrl.Host))
            return url;

        throw new ArgumentException($"Invalid URL: {url}");
    }

    /// <summary>
    ///     Retrieves the host name or a custom host label if provided.
    /// </summary>
    /// <param name="logCustomHostName">A custom host name or label.</param>
    /// <returns>The host name or the custom host label.</returns>
    private static string GetHostName(string logCustomHostName)
    {
        if (!string.IsNullOrWhiteSpace(logCustomHostName))
            return logCustomHostName.ToLower();

        try
        {
            var hostName = Dns.GetHostName();
            return !string.IsNullOrWhiteSpace(hostName) ? hostName.ToLower() : GetHostIpAddress();
        }
        catch
        {
            return GetHostIpAddress().ToLower();
        }
    }

    /// <summary>
    ///     Retrieves the host's IP address.
    /// </summary>
    /// <returns>The first available IPv4 address, or "unknown-host" if not found.</returns>
    private static string GetHostIpAddress()
    {
        try
        {
            var hostAddress = Dns.GetHostAddresses(Dns.GetHostName())
                .FirstOrDefault(ip => ip.AddressFamily == AddressFamily.InterNetwork);
            return hostAddress?.ToString() ?? "unknown-host";
        }
        catch
        {
            return "unknown-host";
        }
    }

    /// <summary>
    ///     Validates the required settings in the <see cref="LoggingSettings" />.
    /// </summary>
    /// <param name="loggingSettings">The settings to validate.</param>
    private static void ValidateRequiredSettings(LoggingSettings loggingSettings)
    {
        if (string.IsNullOrWhiteSpace(loggingSettings.AppName))
        {
            Trace.WriteLine(
                $"Error: The application name ({nameof(loggingSettings.AppName)}) is missing in the configuration.");
            throw new FatalLoggingException("The application name is missing in the configuration.");
        }

        if (string.IsNullOrWhiteSpace(loggingSettings.AppEnvironment))
        {
            Trace.WriteLine(
                $"Error: The application environment ({nameof(loggingSettings.AppEnvironment)}) is missing in the configuration.");
            throw new FatalLoggingException("The application environment is missing in the configuration.");
        }
    }

    /// <summary>
    ///     Provides custom expression formatting for log messages.
    /// </summary>
    private static class CustomExpressionFormatter
    {
        /// <summary>
        ///     Retrieves the format template for logging expressions, with an optional theme.
        /// </summary>
        /// <param name="msgFormat">The custom message format.</param>
        /// <param name="theme">Optional. The template theme. If not specified, no theme is applied.</param>
        /// <returns>An <see cref="ExpressionTemplate" /> object.</returns>
        public static ExpressionTemplate GetFormat(string msgFormat, TemplateTheme? theme = null)
        {
            return theme != null
                ? new ExpressionTemplate(msgFormat, theme: theme)
                : new ExpressionTemplate(msgFormat);
        }
    }
}
