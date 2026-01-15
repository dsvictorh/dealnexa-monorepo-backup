using DealNexa.Net.Sdk.Service.Utils;

namespace DealNexa.Net.Sdk.Service.Constants.Defaults;

/// <summary>
///     Provides constant and default values for application configuration file names.
/// </summary>
public static class ConfigurationDefaults
{
    /// <summary>
    ///     The default name for the main application settings file.
    /// </summary>
    /// <value>appsettings</value>
    /// <remarks>
    ///     Standard configuration file name used in ASP.NET Core and .NET applications.
    ///     Contains the base configuration that applies to all environments.
    /// </remarks>
    public const string AppSettingsFileName = "appsettings";

    /// <summary>
    ///     The default file extension for application settings files.
    /// </summary>
    /// <value>json</value>
    public const string AppSettingsFileExtension = "json";

    /// <summary>
    ///     The configuration section name for logging settings.
    /// </summary>
    /// <value>LoggingSettings</value>
    /// <remarks>
    ///     Used to retrieve logging configuration from the application settings file.
    ///     This section typically contains log levels, output targets, and logging provider settings.
    /// </remarks>
    public const string SectionLoggingSettings = "LoggingSettings";

    /// <summary>
    ///     Gets the complete base application settings file name with extension.
    /// </summary>
    /// <value>appsettings.json</value>
    /// <remarks>
    ///     Combines <see cref="AppSettingsFileName" /> and <see cref="AppSettingsFileExtension" />
    ///     to create the standard configuration file name.
    /// </remarks>
    public static string DefaultAppSettingsJsonFile => $"{AppSettingsFileName}.{AppSettingsFileExtension}";

    /// <summary>
    ///     Gets the environment-specific application settings file name based on the current runtime environment.
    /// </summary>
    /// <value>appsettings.{Environment}.json (e.g., appsettings.Development.json)</value>
    /// <remarks>
    ///     <para>
    ///         Dynamically constructs the file name using the format: appsettings.{Environment}.json.
    ///         This file overrides settings from the base appsettings.json for the specific environment.
    ///     </para>
    ///     <para>
    ///         The environment is determined by <see cref="EnvironmentUtils.RuntimeEnvironment" />.
    ///         Common environment names follow PascalCase convention: Development, Production, Staging.
    ///     </para>
    ///     <para>
    ///         Note: .NET environment names are case-sensitive and should match the convention (e.g., "Development" not
    ///         "development").
    ///     </para>
    /// </remarks>
    public static string EnvironmentalAppSettingsJson =>
        $"{AppSettingsFileName}.{EnvironmentUtils.RuntimeEnvironment}.{AppSettingsFileExtension}";
}
