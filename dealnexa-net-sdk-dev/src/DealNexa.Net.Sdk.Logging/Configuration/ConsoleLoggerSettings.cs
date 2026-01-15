namespace DealNexa.Net.Sdk.Logging.Configuration;

/// <summary>
///     Configuration settings for the console logger.
/// </summary>
public class ConsoleLoggerSettings : LoggerSettingsBase
{
    /// <summary>
    ///     Gets or sets the theme for the console output.
    ///     Values available: "Grayscale", "Literate, "Code"
    /// </summary>
    public string Theme { get; set; } = string.Empty;
}
