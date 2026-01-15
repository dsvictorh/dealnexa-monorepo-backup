namespace DealNexa.Net.Sdk.Logging.Configuration;

/// <summary>
///     Represents the overall logging configuration settings for the application.
/// </summary>
public class LoggingSettings
{
    /// <summary>
    ///     Gets or sets the name of the application.
    /// </summary>
    public string AppName { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the environment in which the application is running.
    ///     Supported environments include Development, Staging, Production, QA, and UAT.
    /// </summary>
    public string AppEnvironment { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the name of the application service, if applicable.
    ///     This is optional and can be left blank if the application does not have specific services.
    /// </summary>
    public string AppService { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the console logging configuration settings.
    /// </summary>
    public ConsoleLoggerSettings ConsoleLogger { get; set; } = new();

    /// <summary>
    ///     Gets or sets the file-based logging configuration settings.
    /// </summary>
    public FileLoggerSettings FileLogger { get; set; } = new();

    /// <summary>
    ///     Gets or sets the Loki-based logging configuration settings.
    /// </summary>
    public LokiLoggerSettings LokiLogger { get; set; } = new();

    /// <summary>
    ///     Gets or sets the sensitive data handling configuration settings.
    ///     Controls redaction of sensitive information such as passwords, API keys, and personal data in log outputs.
    /// </summary>
    public SensitiveDataSettings SensitiveData { get; set; } = new();
}
