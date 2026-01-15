namespace DealNexa.Net.Sdk.Logging.Configuration;

/// <summary>
///     Abstract base class for logger configuration settings.
///     Provides common properties for enabling logging, specifying log levels, and message formatting.
/// </summary>
public abstract class LoggerSettingsBase
{
    public const string DefaultLogMsgFormat =
        "{@t:yyyy-MM-dd HH:mm:ss.fff} [{@l:u4}] [{SourceContext}] {@m:lj}\n{@x}";

    public const string DefaultLogLevel = "INFO";

    /// <summary>
    ///     Gets or sets a value indicating whether this logger is enabled.
    ///     Default is false.
    /// </summary>
    public bool LogEnabled { get; set; } = false;

    /// <summary>
    ///     Gets or sets the log level as a string (e.g., "DEBUG", "INFO", "WARNING", "ERROR").
    ///     Determines the severity of events that will be logged.
    ///     Default is "INFO".
    /// </summary>
    public string LogLevel { get; set; } = DefaultLogLevel;

    /// <summary>
    ///     Gets or sets the format of log messages.
    ///     This format defines how log events are structured.
    ///     If not specified, a default format will be used.
    /// </summary>
    public string LogMsgFormat { get; set; } = DefaultLogMsgFormat;
}
