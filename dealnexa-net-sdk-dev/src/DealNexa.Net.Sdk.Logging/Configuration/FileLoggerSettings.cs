namespace DealNexa.Net.Sdk.Logging.Configuration;

/// <summary>
///     Represents configuration settings for file-based logging.
/// </summary>
public class FileLoggerSettings : LoggerSettingsBase
{
    /// <summary>
    ///     Gets or sets the folder where log files are stored.
    ///     If not specified, log files are created in the application's working directory.
    /// </summary>
    public string LogFolder { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the name of the log file.
    ///     If not specified, the application name is used as the default file name.
    /// </summary>
    public string LogFileName { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the maximum file size (in bytes) before rolling over to a new file.
    ///     The default is 5 MB.
    /// </summary>
    public int LogFileMaxBytes { get; set; } = 5 * 1024 * 1024; // 5 MB

    /// <summary>
    ///     Gets or sets the number of backup log files to retain.
    ///     The default is 10.
    /// </summary>
    public int LogFileBackupCount { get; set; } = 10;
}
