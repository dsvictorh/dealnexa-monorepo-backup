namespace DealNexa.Net.Sdk.Logging.Configuration;

/// <summary>
///     Represents configuration settings for the Loki logging service.
/// </summary>
public class LokiLoggerSettings : LoggerSettingsBase
{
    /// <summary>
    ///     Gets or sets the base URL of the Loki logging service.
    /// </summary>
    public string LokiBaseUrl { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets the tenant identifier for Loki, if applicable.
    ///     This may be required for multi-tenant Loki setups.
    /// </summary>
    public string LokiTenant { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets an optional custom host label to be used in Loki log entries.
    ///     If not set, the machine's hostname or IP address is typically used.
    /// </summary>
    public string LokiCustomHostLabel { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets an optional username for Loki authentication.
    ///     Leave empty if authentication is not required.
    /// </summary>
    public string LokiUsername { get; set; } = string.Empty;

    /// <summary>
    ///     Gets or sets an optional password for Loki authentication.
    ///     Leave empty if authentication is not required.
    /// </summary>
    public string LokiPassword { get; set; } = string.Empty;
}
